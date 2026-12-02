using Eurodan.Core.Models;
using Eurodan.Core.Services;
using Eurodan.Tests.Fakes;
using Eurodan.WPF.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Eurodan.Tests.ViewModelTests
{
    [TestClass]
    public class ClientViewModelTests
    {
        private FakeClientRepository _clientRepository = null!;
        private FakeProjectRepository _projectRepository = null!;
        private FakeConfirmationService _confirmationService = null!;
        private ClientService _clientService = null!;

        [TestInitialize]
        public void Setup()
        {
            _clientRepository = new FakeClientRepository();
            _projectRepository = new FakeProjectRepository();
            _confirmationService = new FakeConfirmationService();

            _clientService = new ClientService(
                _clientRepository,
                _projectRepository);
        }

        private ClientViewModel CreateViewModel()
        {
            return new ClientViewModel(
                _clientService,
                _confirmationService);
        }

        private Client CreateClient(
            int id = 1,
            string companyName = "This Company",
            string contactName = "This Contact",
            string email = "contact@example.com",
            string phone = "12345678")
        {
            return new Client
            {
                ClientId = id,
                CompanyName = companyName,
                ContactName = contactName,
                Email = email,
                Phone = phone
            };
        }

        //INITIALIZATION & SELECTION
        [TestMethod]
        public void Constructor_WhenClientsExist_LoadsClients()
        {
            var client = CreateClient();

            _clientRepository.Clients.Add(client);

            var viewModel = CreateViewModel();

            var loadedClient = Assert.ContainsSingle(viewModel.Clients);

            Assert.AreEqual(client.ClientId, loadedClient.ClientId);
            Assert.AreEqual(client.CompanyName, loadedClient.CompanyName);
            Assert.AreEqual(client.ContactName, loadedClient.ContactName);
            Assert.AreEqual(client.Email, loadedClient.Email);
            Assert.AreEqual(client.Phone, loadedClient.Phone);
        }

        [TestMethod]
        public void SelectedClient_WhenClientSelected_PopulatesFieldsAndEnablesEditMode()
        {
            //Arrange
            var client = CreateClient();
            var viewModel = CreateViewModel();

            //Act
            viewModel.SelectedClient = client;

            //Assert
            Assert.AreEqual(client.CompanyName, viewModel.CompanyName);
            Assert.AreEqual(client.ContactName, viewModel.ContactName);
            Assert.AreEqual(client.Email, viewModel.Email);
            Assert.AreEqual(client.Phone, viewModel.Phone);
            Assert.IsTrue(viewModel.IsEditMode);
        }

        [TestMethod]
        public void SelectedClient_WhenDeselected_ClearsFieldsAndDisablesEditMode()
        {
            //Arrange
            var client = CreateClient();
            var viewModel = CreateViewModel();

            viewModel.SelectedClient = client;

            //Act
            viewModel.SelectedClient = null;

            //Assert
            Assert.IsNull(viewModel.SelectedClient);
            Assert.AreEqual(string.Empty, viewModel.CompanyName);
            Assert.IsNull(viewModel.ContactName);
            Assert.IsNull(viewModel.Email);
            Assert.IsNull(viewModel.Phone);
            Assert.IsFalse(viewModel.IsEditMode);
        }

        [TestMethod]
        public void CompanyName_WhenValueChanged_RaisesPropertyChanged()
        {
            //Arrange
            var viewModel = CreateViewModel();

            bool propertyChangedCalled = false;

            viewModel.PropertyChanged += (sender, e) =>
            {
                if (nameof(viewModel.CompanyName) == e.PropertyName)
                {
                    propertyChangedCalled = true;
                }
            };

            //Act
            viewModel.CompanyName = "New Company Name";

            //Assert
            Assert.IsTrue(propertyChangedCalled);
        }

        [TestMethod]
        public void CompanyName_WhenValueUnchanged_DoesNotRaisePropertyChanged()
        {
            //Arrange
            var viewModel = CreateViewModel();

            bool propertyChangedCalled = false;

            viewModel.CompanyName = "This Company";

            viewModel.PropertyChanged += (sender, e) =>
            {
                if (nameof(viewModel.CompanyName) == e.PropertyName)
                {
                    propertyChangedCalled = true;
                }
            };

            //Act
            viewModel.CompanyName = "This Company";

            //Assert
            Assert.IsFalse(propertyChangedCalled);
        }

        //COMMAND AVAILABILITY
        [TestMethod]
        public void Commands_WhenNoClientSelected_HaveExpectedAvailability()
        {
            //Arrange
            var viewModel = CreateViewModel();

            viewModel.CompanyName = "This Company";
            viewModel.ContactName = "This Contact";
            viewModel.Email = "contact@example.com";
            viewModel.Phone = "12345678";

            //Act & Assert
            Assert.IsTrue(viewModel.RegisterClientCommand.CanExecute(null));
            Assert.IsFalse(viewModel.UpdateClientCommand.CanExecute(null));
            Assert.IsFalse(viewModel.DeleteClientCommand.CanExecute(null));
            Assert.IsTrue(viewModel.ClearClientFormCommand.CanExecute(null));
        }

        [TestMethod]
        public void Commands_WhenClientSelected_HaveExpectedAvailability()
        {
            //Arrange
            var client = CreateClient();
            var viewModel = CreateViewModel();

            //Act
            viewModel.SelectedClient = client;

            //Assert
            Assert.IsFalse(viewModel.RegisterClientCommand.CanExecute(null));
            Assert.IsFalse(viewModel.UpdateClientCommand.CanExecute(null));
            Assert.IsTrue(viewModel.DeleteClientCommand.CanExecute(null));
            Assert.IsTrue(viewModel.ClearClientFormCommand.CanExecute(null));
        }

        [TestMethod]
        public void SelectedClient_WhenSelectionChanges_RaisesCanExecuteChanged()
        {
            //Arrange
            var client = CreateClient();
            var viewModel = CreateViewModel();

            int registerEventCount = 0;
            int updateEventCount = 0;
            int deleteEventCount = 0;

            viewModel.RegisterClientCommand.CanExecuteChanged +=
                (sender, e) => registerEventCount++;

            viewModel.UpdateClientCommand.CanExecuteChanged +=
                (sender, e) => updateEventCount++;

            viewModel.DeleteClientCommand.CanExecuteChanged +=
                (sender, e) => deleteEventCount++;

            //Act - Select client
            viewModel.SelectedClient = client;

            //Assert
            Assert.IsGreaterThan(0, registerEventCount);
            Assert.IsGreaterThan(0, updateEventCount);
            Assert.IsGreaterThan(0, deleteEventCount);

            //Reset event counters
            registerEventCount = 0;
            updateEventCount = 0;
            deleteEventCount = 0;

            //Act - Deselect client
            viewModel.SelectedClient = null;

            //Assert
            Assert.IsGreaterThan(0, registerEventCount);
            Assert.IsGreaterThan(0, updateEventCount);
            Assert.IsGreaterThan(0, deleteEventCount);
        }

        //CLEAR CLIENT FORM
        [TestMethod]
        public void ClearClientFormCommand_WhenExecuted_ResetsForm()
        {
            //Arrange
            var client = CreateClient();
            var viewModel = CreateViewModel();

            viewModel.SelectedClient = client;
            
            _confirmationService.ConfirmResult = false;
            viewModel.DeleteClientCommand.Execute(null);

            Assert.IsFalse(string.IsNullOrEmpty(viewModel.StatusMessage));

            //Act
            viewModel.ClearClientFormCommand.Execute(null);

            //Assert
            Assert.IsNull(viewModel.SelectedClient);
            Assert.AreEqual(string.Empty, viewModel.CompanyName);
            Assert.AreEqual(string.Empty, viewModel.ContactName);
            Assert.AreEqual(string.Empty, viewModel.Email);
            Assert.AreEqual(string.Empty, viewModel.Phone);
            Assert.AreEqual(string.Empty, viewModel.StatusMessage);
            Assert.IsFalse(viewModel.IsEditMode);
        }

        //REGISTER_CLIENT_COMMAND
        [TestMethod]
        public void RegisterClientCommand_WhenSuccessful_RegistersClientAndRefreshesList()
        {
            //Arrange
            var viewModel = CreateViewModel();

            viewModel.CompanyName = "This Company";
            viewModel.ContactName = "This Contact";
            viewModel.Email = "contact@example.com";
            viewModel.Phone = "12345678";

            //Act
            viewModel.RegisterClientCommand.Execute(null);

            //Assert - Repository
            Assert.IsTrue(_clientRepository.AddCalled);

            var registeredClient = Assert.ContainsSingle(_clientRepository.Clients);

            Assert.AreEqual("This Company", registeredClient.CompanyName);
            Assert.AreEqual("This Contact", registeredClient.ContactName);
            Assert.AreEqual("contact@example.com", registeredClient.Email);
            Assert.AreEqual("12345678", registeredClient.Phone);

            //Assert - Refreshed collection
            var loadedClient = Assert.ContainsSingle(viewModel.Clients);

            Assert.AreEqual(registeredClient.ClientId, loadedClient.ClientId);
            Assert.AreEqual("This Company", loadedClient.CompanyName);
            Assert.AreEqual("This Contact", loadedClient.ContactName);
            Assert.AreEqual("contact@example.com", loadedClient.Email);
            Assert.AreEqual("12345678", loadedClient.Phone);

            //Assert - Form and status message
            Assert.IsNull(viewModel.SelectedClient);
            Assert.AreEqual(string.Empty, viewModel.CompanyName);
            Assert.AreEqual(string.Empty, viewModel.ContactName);
            Assert.AreEqual(string.Empty, viewModel.Email);
            Assert.AreEqual(string.Empty, viewModel.Phone);
            Assert.IsFalse(viewModel.IsEditMode);

            Assert.AreEqual(
                $"New client registered! ID: {registeredClient.ClientId}",
                viewModel.StatusMessage);
        }

        [TestMethod]
        public void RegisterClientCommand_WhenCompanyNameIsEmpty_DisplaysValidationError()
        {
            //Arrange
            var viewModel = CreateViewModel();

            viewModel.CompanyName = string.Empty;
            viewModel.ContactName = "This Contact";
            viewModel.Email = "contact@example.com";
            viewModel.Phone = "12345678";

            var exception = Assert.ThrowsExactly<ArgumentException>(() =>
                _clientService.RegisterClient(new Client
                {
                    CompanyName = viewModel.CompanyName,
                    ContactName = viewModel.ContactName,
                    Email = viewModel.Email,
                    Phone = viewModel.Phone
                }));

            //Act
            viewModel.RegisterClientCommand.Execute(null);

            //Assert
            Assert.IsFalse(_clientRepository.AddCalled);
            Assert.IsEmpty(_clientRepository.Clients);
            Assert.IsEmpty(viewModel.Clients);
            Assert.AreEqual(exception.Message, viewModel.StatusMessage);
        }

        //UPDATE_CLIENT_COMMAND
        [TestMethod]
        public void UpdateClientCommand_WhenSuccessful_UpdatesClientAndRefreshesList()
        {
            //Arrange
            var client = CreateClient();

            _clientRepository.Clients.Add(client);

            var viewModel = CreateViewModel();

            viewModel.SelectedClient = client;
            viewModel.CompanyName = "Updated Company";
            viewModel.ContactName = "Updated Contact";
            viewModel.Email = "updated@example.com";
            viewModel.Phone = "87654321";

            //Act
            viewModel.UpdateClientCommand.Execute(null);

            //Assert - Repository
            Assert.IsTrue(_clientRepository.UpdatedCalled);

            var updatedClient = Assert.ContainsSingle(_clientRepository.Clients);

            Assert.AreEqual(client.ClientId, updatedClient.ClientId);
            Assert.AreEqual("Updated Company", updatedClient.CompanyName);
            Assert.AreEqual("Updated Contact", updatedClient.ContactName);
            Assert.AreEqual("updated@example.com", updatedClient.Email);
            Assert.AreEqual("87654321", updatedClient.Phone);

            //Assert - Refreshed collection
            var loadedClient = Assert.ContainsSingle(viewModel.Clients);

            Assert.AreEqual(client.ClientId, loadedClient.ClientId);
            Assert.AreEqual("Updated Company", loadedClient.CompanyName);
            Assert.AreEqual("Updated Contact", loadedClient.ContactName);
            Assert.AreEqual("updated@example.com", loadedClient.Email);
            Assert.AreEqual("87654321", loadedClient.Phone);

            //Assert - Form and status message
            Assert.IsNull(viewModel.SelectedClient);
            Assert.AreEqual(string.Empty, viewModel.CompanyName);
            Assert.IsNull(viewModel.ContactName);
            Assert.IsNull(viewModel.Email);
            Assert.IsNull(viewModel.Phone);
            Assert.IsFalse(viewModel.IsEditMode);
            Assert.AreEqual("Client updated successfully.", viewModel.StatusMessage);
        }

        //DELETE_CLIENT_COMMAND
        [TestMethod]
        public void DeleteClientCommand_WhenSuccessful_DeletesClientAndRefreshesList()
        {
            //Arrange
            var client = CreateClient();

            _clientRepository.Clients.Add(client);
            _confirmationService.ConfirmResult = true;

            var viewModel = CreateViewModel();

            viewModel.SelectedClient = client;

            //Act
            viewModel.DeleteClientCommand.Execute(null);

            //Assert - Repository and collection
            Assert.IsTrue(_confirmationService.ConfirmCalled);
            Assert.IsTrue(_clientRepository.DeleteCalled);
            Assert.IsEmpty(_clientRepository.Clients);
            Assert.IsEmpty(viewModel.Clients);

            //Assert - Form and status message
            Assert.IsNull(viewModel.SelectedClient);
            Assert.AreEqual(string.Empty, viewModel.CompanyName);
            Assert.AreEqual(string.Empty, viewModel.ContactName);
            Assert.AreEqual(string.Empty, viewModel.Email);
            Assert.AreEqual(string.Empty, viewModel.Phone);
            Assert.IsFalse(viewModel.IsEditMode);

            Assert.AreEqual(
                $"{client.CompanyName} deleted successfully.",
                viewModel.StatusMessage);
        }

        [TestMethod]
        public void DeleteClientCommand_WhenConfirmationCancelled_DoesNotDeleteClient()
        {
            //Arrange
            var client = CreateClient();

            _clientRepository.Clients.Add(client);
            _confirmationService.ConfirmResult = false;

            var viewModel = CreateViewModel();

            viewModel.SelectedClient = client;

            //Act
            viewModel.DeleteClientCommand.Execute(null);

            //Assert - Confirmation
            Assert.IsTrue(_confirmationService.ConfirmCalled);

            Assert.AreEqual(
                $"Are you sure you want to delete client: {client.CompanyName}?",
                _confirmationService.LastMessage);

            Assert.AreEqual("Delete Client", _confirmationService.LastTitle);

            //Assert - Repository and collection
            Assert.IsFalse(_clientRepository.DeleteCalled);
            Assert.ContainsSingle(_clientRepository.Clients);
            Assert.ContainsSingle(viewModel.Clients);

            //Assert - Form and status message
            Assert.AreEqual(client, viewModel.SelectedClient);
            Assert.IsTrue(viewModel.IsEditMode);
            Assert.AreEqual("Client deletion cancelled.", viewModel.StatusMessage);
        }

        [TestMethod]
        public void DeleteClientCommand_WhenClientIsAssociatedWithProject_DisplaysError()
        {
            //Arrange
            var client = CreateClient();

            var project = new Project
            {
                ProjectId = 1,
                ClientId = client.ClientId
            };

            _clientRepository.Clients.Add(client);
            _projectRepository.Projects.Add(project);
            _confirmationService.ConfirmResult = true;

            var viewModel = CreateViewModel();

            viewModel.SelectedClient = client;

            var exception = Assert.ThrowsExactly<InvalidOperationException>(() =>
                _clientService.DeleteClient(client.ClientId));

            //Act
            viewModel.DeleteClientCommand.Execute(null);

            //Assert - Repository and collection
            Assert.IsTrue(_confirmationService.ConfirmCalled);
            Assert.IsFalse(_clientRepository.DeleteCalled);
            Assert.ContainsSingle(_clientRepository.Clients);
            Assert.ContainsSingle(viewModel.Clients);

            //Assert - Form and status message
            Assert.AreEqual(client, viewModel.SelectedClient);
            Assert.IsTrue(viewModel.IsEditMode);
            Assert.AreEqual(exception.Message, viewModel.StatusMessage);
        }

        //REFRESH
        [TestMethod]
        public void Refresh_WhenExecuted_ResetsFormAndReloadsClients()
        {
            //Arrange
            var originalClient = CreateClient(
                id: 1,
                companyName: "Original Company");

            _clientRepository.Clients.Add(originalClient);

            var viewModel = CreateViewModel();

            viewModel.SelectedClient = originalClient;
            
            _confirmationService.ConfirmResult = false;
            viewModel.DeleteClientCommand.Execute(null);

            Assert.IsFalse(string.IsNullOrEmpty(viewModel.StatusMessage));

            var newClient = CreateClient(
                id: 2,
                companyName: "New Company",
                contactName: "New Contact",
                email: "new@example.com",
                phone: "87654321");

            _clientRepository.Clients.Clear();
            _clientRepository.Clients.Add(newClient);

            //Act
            viewModel.Refresh();

            //Assert - Refreshed collection
            var loadedClient = Assert.ContainsSingle(viewModel.Clients);

            Assert.AreEqual(newClient.ClientId, loadedClient.ClientId);
            Assert.AreEqual(newClient.CompanyName, loadedClient.CompanyName);
            Assert.AreEqual(newClient.ContactName, loadedClient.ContactName);
            Assert.AreEqual(newClient.Email, loadedClient.Email);
            Assert.AreEqual(newClient.Phone, loadedClient.Phone);

            //Assert - Form and status message
            Assert.IsNull(viewModel.SelectedClient);
            Assert.AreEqual(string.Empty, viewModel.CompanyName);
            Assert.AreEqual(string.Empty, viewModel.ContactName);
            Assert.AreEqual(string.Empty, viewModel.Email);
            Assert.AreEqual(string.Empty, viewModel.Phone);
            Assert.AreEqual(string.Empty, viewModel.StatusMessage);
            Assert.IsFalse(viewModel.IsEditMode);
        }
    }
}
