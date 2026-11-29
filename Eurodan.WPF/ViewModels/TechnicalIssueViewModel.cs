using Eurodan.Core.Models;
using Eurodan.Core.Services;
using Eurodan.WPF.Commands;
using Eurodan.WPF.Services;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace Eurodan.WPF.ViewModels
{
    public class TechnicalIssueViewModel : ViewModelBase
    {
        private readonly TechnicalIssueService _technicalIssueService;
        private readonly IConfirmationService _confirmationService;
        public ObservableCollection<TechnicalIssue> TechnicalIssues { get; } = new();
        private TechnicalIssue? _selectedIssue;
        public TechnicalIssue? SelectedIssue
        {

            get => _selectedIssue;
            set
            {
                if (_selectedIssue != value)
                {
                    _selectedIssue = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsEditMode));

                    Name = value?.Name ?? string.Empty;
                    Description = value?.Description;

                    DeleteIssueCommand.RaiseCanExecuteChanged();
                    UpdateIssueCommand.RaiseCanExecuteChanged();
                    AddIssueCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                    AddIssueCommand.RaiseCanExecuteChanged();
                    UpdateIssueCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private string? _description;
        public string? Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged();
                    UpdateIssueCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                if (_statusMessage != value)
                {
                    _statusMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsEditMode => SelectedIssue != null;

        public RelayCommand AddIssueCommand { get; }
        public RelayCommand UpdateIssueCommand { get; }
        public RelayCommand DeleteIssueCommand { get; }
        public RelayCommand ClearIssueFormCommand { get; }

        public TechnicalIssueViewModel(
            TechnicalIssueService technicalIssueService,
            IConfirmationService confirmationService)
        {
            _technicalIssueService = technicalIssueService;
            _confirmationService = confirmationService;

            AddIssueCommand = new RelayCommand(
                AddIssue,
                _ => !IsEditMode && !string.IsNullOrWhiteSpace(Name));
            UpdateIssueCommand = new RelayCommand(
                UpdateIssue,
                CanUpdateIssue);
            DeleteIssueCommand = new RelayCommand(
                DeleteIssue,
                _ => IsEditMode);
            ClearIssueFormCommand = new RelayCommand(
                _ => ClearIssueForm());

            LoadIssues();
        }

        private bool CanUpdateIssue(object? parameter)
        {
            if (SelectedIssue is null || string.IsNullOrWhiteSpace(Name))
            {
                return false;
            }

            return SelectedIssue.Name.Trim() != Name.Trim() ||
                   (SelectedIssue.Description ?? string.Empty).Trim() !=
                   (Description ?? string.Empty).Trim();
        }

        private void AddIssue(object? parameter)
        {
            TechnicalIssue technicalIssue = new TechnicalIssue
            {
                Name = Name,
                Description = Description
            };

            try
            {
                _technicalIssueService.CreateTechnicalIssue(technicalIssue);

                StatusMessage = $"New technical issue {technicalIssue.Name} added.";

                // Clearing the fields to avoid double-clicking for double registering
                Name = "";
                Description = "";
                SelectedIssue = null;
            }
            catch (ArgumentException ex)
            {
                StatusMessage = ex.Message;
                return;
            }
            catch (DbException)
            {
                StatusMessage = "Could not save the technical issue because of a database error. Please try again.";
                return;
            }
            catch (Exception)
            {
                StatusMessage = "An unexpected error occurred while saving the technical issue.";
                return;
            }

            try
            {
                LoadIssues();

            }
            catch (Exception)
            {
                StatusMessage = "The technical issue was saved, but could not reload the list.";
                return;
            }
        }

        private void UpdateIssue(object? parameter)
        {
            if (SelectedIssue == null)
            {
                StatusMessage = "Please select a technical issue to update.";
                return;
            }

            var updatedIssue = new TechnicalIssue
            {
                TechnicalIssueId = SelectedIssue.TechnicalIssueId,
                Name = Name,
                Description = Description
            };

            try
            {
                bool updated = _technicalIssueService.UpdateTechnicalIssue(updatedIssue);

                if (!updated)
                {
                    StatusMessage = "The selected technical issue could not be updated.";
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
                StatusMessage = "Could not update the technical issue because of a database error. Please try again.";
                return;
            }
            catch (Exception)
            {
                StatusMessage = "An unexpected error occurred while updating the technical issue.";
                return;
            }

            // Successfully updated, clear the fields and reload the issues
            try
            {
                SelectedIssue = null;
                Name = "";
                Description = "";
                LoadIssues();
                StatusMessage = $"Technical issue {updatedIssue.Name} updated successfully.";
            }
            catch (Exception)
            {
                StatusMessage = $"The technical issue {updatedIssue.Name} was updated, but could not reload the list.";
                return;
            }
        }

        private void DeleteIssue(object? parameter)
        {
            if (SelectedIssue == null)
            {
                StatusMessage = "Please select a technical issue to delete.";
                return;
            }

            int technicalIssueId = SelectedIssue.TechnicalIssueId;
            string name = SelectedIssue.Name;

            if (!_confirmationService.Confirm(
                $"Are you sure you want to delete technical issue: {name}?",
                "Delete Technical Issue"))
            {
                StatusMessage = "Technical issue deletion cancelled.";
                return;
            }

            try
            {
                bool deleted = _technicalIssueService.DeleteTechnicalIssue(technicalIssueId);

                if (!deleted)
                {
                    StatusMessage = $"The technical issue {name} could not be deleted.";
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
                StatusMessage = "Could not delete the technical issue because of a database error. Please try again.";
                return;
            }
            catch (Exception)
            {
                StatusMessage = "An unexpected error occurred while deleting the technical issue.";
                return;
            }

            // Successfully deleted, clear the fields and reload the issues
            try
            {
                SelectedIssue = null;
                Name = "";
                Description = "";
                LoadIssues();
                StatusMessage = $"Technical issue: {name} deleted successfully.";
            }
            catch (Exception)
            {
                StatusMessage = $"The technical issue was deleted, but could not reload the list.";
                return;
            }
        }

        private void LoadIssues()
        {
            var newIssues = _technicalIssueService.GetAllTechnicalIssues();

            TechnicalIssues.Clear();
            foreach (var issue in newIssues)
            {
                TechnicalIssues.Add(issue);
            }
        }

        private void ClearIssueForm()
        {
            SelectedIssue = null;
            Name = "";
            Description = "";
            StatusMessage = "";
        }

        public void Refresh()
        {
            ClearIssueForm();

            try
            {
                LoadIssues();
            }
            catch (DbException)
            {
                StatusMessage = "Could not load the technical issues because of a database error. Please try again.";
                return;
            }
            catch (Exception)
            {
                StatusMessage = "An unexpected error occurred while loading the technical issues.";
                return;
            }
        }
    }
}
