using Eurodan.Core.Models;
using Eurodan.Core.Services;
using Eurodan.WPF.Commands;
using Eurodan.WPF.Services;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace Eurodan.WPF.ViewModels
{
    public class ClientViewModel : ViewModelBase
    {
        private readonly ClientService _clientService;
        private readonly IConfirmationService _confirmationService;
        private List<Client> _allClients = new();  // Holds all clients for filtering

        public ObservableCollection<Client> Clients { get; } = new();

        private Client? _selectedClient;

        public Client? SelectedClient
        {
            get => _selectedClient;
            set
            {
                if (_selectedClient != value)
                {
                    _selectedClient = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsEditMode));

                    CompanyName = value?.CompanyName ?? string.Empty;
                    ContactName = value?.ContactName;
                    Email = value?.Email;
                    Phone = value?.Phone;

                    DeleteClientCommand.RaiseCanExecuteChanged();
                    RegisterClientCommand.RaiseCanExecuteChanged();
                    UpdateClientCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private string _companyName = string.Empty;
        public string CompanyName
        {
            get => _companyName;
            set
            {
                if (_companyName != value)
                {
                    _companyName = value;
                    OnPropertyChanged();
                    RegisterClientCommand.RaiseCanExecuteChanged();
                    UpdateClientCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private string? _contactName;
        public string? ContactName
        {
            get => _contactName;
            set
            {
                if (_contactName != value)
                {
                    _contactName = value;
                    OnPropertyChanged();
                    UpdateClientCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private string? _email;
        public string? Email
        {
            get => _email;
            set
            {
                if (_email != value)
                {
                    _email = value;
                    OnPropertyChanged();
                    UpdateClientCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private string? _phone;
        public string? Phone
        {
            get => _phone;
            set
            {
                if (_phone != value)
                {
                    _phone = value;
                    OnPropertyChanged();
                    UpdateClientCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged();
                    ApplyClientFilter();
                }
            }
        }


        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            private set
            {
                if (_statusMessage != value)
                {
                    _statusMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsEditMode => SelectedClient != null;  // Editing when a client is selected, otherwise registering a new client.

        public RelayCommand RegisterClientCommand { get; }
        public RelayCommand UpdateClientCommand { get; }
        public RelayCommand DeleteClientCommand { get; }
        public RelayCommand ClearClientFormCommand { get; }

        public ClientViewModel(
            ClientService clientService,
            IConfirmationService confirmationService)
        {
            _clientService = clientService;
            _confirmationService = confirmationService;

            RegisterClientCommand = new RelayCommand(
                RegisterClient,
                _ => !IsEditMode && !string.IsNullOrWhiteSpace(CompanyName));
            UpdateClientCommand = new RelayCommand(
                UpdateClient,
                CanUpdateClient);
            DeleteClientCommand = new RelayCommand(
                DeleteClient,
                _ => IsEditMode);
            ClearClientFormCommand = new RelayCommand(
                _ => ClearClientForm()); // Lambda expression to call ClearClientForm without parameters
            LoadClients();
        }

        private bool CanUpdateClient(object? parameter)
        {
            if (SelectedClient is null ||
                string.IsNullOrWhiteSpace(CompanyName))
            {
                return false; // Cannot update if no client is selected or if the company name is empty.
            }

            return SelectedClient.CompanyName.Trim() != CompanyName.Trim() ||  // Trim() so spaces do not count as a change
                   (SelectedClient.ContactName ?? string.Empty).Trim() !=   // null coalescing operator to handle null values, since null != empty string
                   (ContactName ?? string.Empty).Trim() ||
                   (SelectedClient.Email ?? string.Empty).Trim() !=
                   (Email ?? string.Empty).Trim() ||
                   (SelectedClient.Phone ?? string.Empty).Trim() !=
                   (Phone ?? string.Empty).Trim();
        }

        private void RegisterClient(object? parameter)
        {
            Client client = BuildClientFromForm(0); // 0 for new client, as the ID will be generated by the database

            try
            {
                int id = _clientService.RegisterClient(client);

                // Clearing the fields to avoid double-clicking for double registering
                ClearClientForm();

                StatusMessage = $"New client registered! ID: {id}";
            }
            catch (ArgumentException ex)
            {
                StatusMessage = ex.Message;
                return;
            }
            catch (DbException)
            {
                StatusMessage = "Could not save the client because of a database error. Please try again.";
                return;
            }
            catch (Exception)
            {
                StatusMessage = "An unexpected error occurred while saving the client.";
                return;
            }

            try
            {
                LoadClients();
            }
            catch (Exception)
            {
                StatusMessage = "The client was registered, but the list could not be refreshed.";
            }
        }

        private void UpdateClient(object? parameter)
        {
            if (SelectedClient == null)
            {
                StatusMessage = "Please select a client to update.";
                return;
            }

            var updatedClient = BuildClientFromForm(SelectedClient.ClientId);

            try
            {
                bool updated = _clientService.UpdateClient(updatedClient);

                if (!updated)
                {
                    StatusMessage = "The selected client could not be found.";
                    return;
                }
            }
            catch (ArgumentException ex)
            {
                StatusMessage = ex.Message;
                return;
            }
            catch (DbException)
            {
                StatusMessage = "Could not update the client because of a database error. Please try again.";
                return;
            }
            catch (Exception)
            {
                StatusMessage = "An unexpected error occurred while updating the client.";
                return;
            }

            try
            {
                SelectedClient = null;
                LoadClients();
                StatusMessage = "Client updated successfully.";
            }
            catch (Exception)
            {
                StatusMessage = "The client was updated, but the list could not be refreshed.";
            }
        }

        private void DeleteClient(object? parameter)
        {
            if (SelectedClient == null)
            {
                StatusMessage = "Please select a client to delete.";
                return;
            }

            int clientId = SelectedClient.ClientId;
            string companyName = SelectedClient.CompanyName;

            if (!_confirmationService.Confirm(
                $"Are you sure you want to delete client: {companyName}?",
                "Delete Client"))
            {
                StatusMessage = "Client deletion cancelled.";
                return;
            }

            try
            {
                bool deleted = _clientService.DeleteClient(clientId);

                if (!deleted)
                {
                    StatusMessage = $"The client {companyName} could not be deleted.";
                    return;
                }
            }
            catch (ArgumentException ex)
            {
                StatusMessage = ex.Message;
                return;
            }
            catch (InvalidOperationException ex)
            {
                StatusMessage = ex.Message;
                return;
            }
            catch (DbException)
            {
                StatusMessage = "Could not delete the client because of a database error. Please try again.";
                return;
            }
            catch (Exception)
            {
                StatusMessage = "An unexpected error occurred while deleting the client.";
                return;
            }

            // Successfully deleted, clear the fields and reload the issues
            try
            {
                ClearClientForm();
                LoadClients();
                StatusMessage = $"{companyName} deleted successfully.";
            }
            catch (Exception)
            {
                StatusMessage = $"The client was deleted, but could not reload the list.";
                return;
            }
        }

        private Client BuildClientFromForm(int clientId)
        {
            return new Client
            {
                ClientId = clientId,
                CompanyName = CompanyName,
                ContactName = ContactName,
                Email = Email,
                Phone = Phone
            };
        }

        private void LoadClients()
        {
            _allClients = _clientService.GetAllClients();
            ApplyClientFilter();
        }

        private void ApplyClientFilter()
        {
            var searchText = SearchText?.Trim() ?? string.Empty; // Ensure SearchText is not null and trimmed

            Clients.Clear();
            foreach (var client in _allClients)
            {
                if (searchText.Length == 0 ||
                    client.CompanyName.Contains(
                        searchText, StringComparison.OrdinalIgnoreCase))
                {
                    Clients.Add(client);
                }
            }
        }

        private void ClearClientForm()
        {
            SelectedClient = null;
            CompanyName = "";
            ContactName = "";
            Email = "";
            Phone = "";
            StatusMessage = "";
        }

        public void Refresh()
        {
            ClearClientForm();
            try
            {
                LoadClients();
            }
            catch (DbException)
            {
                StatusMessage = "Could not refresh the client list due to a database error. Please try again.";
            }
            catch (Exception)
            {
                StatusMessage = "An unexpected error occurred while refreshing the client list.";
            }
        }
    }
}
