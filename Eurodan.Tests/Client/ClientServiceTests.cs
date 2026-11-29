using Eurodan.Core.Models;
using Eurodan.Core.Services;
using Eurodan.Tests.Fakes;
using Eurodan.Tests.ProjectTests;

namespace Eurodan.Tests
{
    [TestClass]
    public class ClientServiceTests
    {
        [TestMethod]
        public void RegisterClient_MissingCompanyName_ThrowsArgumentException()
        {
            var clientRepository = new FakeClientRepository();
            var projectRepository = new FakeProjectRepository();

            var service = new ClientService(clientRepository, projectRepository);

            var client = new Client
            {
                CompanyName = "",
                ContactName = "This Client"
            };

            Assert.ThrowsExactly<ArgumentException>(() => service.RegisterClient(client));
            Assert.IsFalse(clientRepository.AddCalled);
        }

        [TestMethod]
        public void RegisterClient_NullContactName_ValidClient_ReturnsClientId()
        {
            var clientRepository = new FakeClientRepository();
            var projectRepository = new FakeProjectRepository();

            var service = new ClientService(clientRepository, projectRepository);

            var client = new Client
            {
                CompanyName = "This Client",
                ContactName = null
            };

            int id = service.RegisterClient(client);

            Assert.IsTrue(clientRepository.AddCalled);
            Assert.AreEqual(12, id);
        }

        [TestMethod]
        public void RegisterClient_ValidClient_ReturnsClientId()
        {

            var clientRepository = new FakeClientRepository();
            var projectRepository = new FakeProjectRepository();

            var service = new ClientService(clientRepository, projectRepository);


            var client = new Client
            {
                CompanyName = "This Client",
                ContactName = "Client Clienton"
            };

            int id = service.RegisterClient(client);

            Assert.IsTrue(clientRepository.AddCalled);
            Assert.AreEqual(12, id);
        }

        //Tests whether deletion can be completed when Client is still assigned to project.
        [TestMethod]
        public void DeleteClient_AssignedToActiveProject_ThrowsInvalidOperationException()
        {
            var clientRepository = new FakeClientRepository();
            var projectRepository = new FakeProjectRepository();

            var service = new ClientService(clientRepository, projectRepository);

            var project = new Project
            {
                ProjectId = 23,
                ClientId = 5,
                IsArchived = false
            };

            var client = new Client
            {
                ClientId = 5,
                CompanyName = "Smoke Control"
            };


            clientRepository.Clients.Add(client);
            projectRepository.Projects.Add(project);

            Assert.ThrowsExactly<InvalidOperationException>(() => service.DeleteClient(5));
            Assert.IsFalse(clientRepository.DeleteCalled);
        }

        //Tests whether deletion can be completed when Client is still assigned to an archived project.
        [TestMethod]
        public void DeleteClient_AssignedToArchivedProject_ThrowsInvalidOperationexception()
        {
            var clientRepository = new FakeClientRepository();
            var projectRepository = new FakeProjectRepository();

            var service = new ClientService(clientRepository, projectRepository);

            var project = new Project
            {
                ProjectId = 23,
                ClientId = 5,
                IsArchived = true
            };

            var client = new Client
            {
                ClientId = 5,
                CompanyName = "Smoke Control"
            };


            clientRepository.Clients.Add(client);
            projectRepository.Projects.Add(project);

            Assert.ThrowsExactly<InvalidOperationException>(() => service.DeleteClient(5));
            Assert.IsFalse(clientRepository.DeleteCalled);
        }

        //Tests whether deletion can be completed when ClientId does not exist.
        [TestMethod]
        public void DeleteClient_UnknownId_ReturnsFalse()
        {
            var clientRepository = new FakeClientRepository();
            var projectRepository = new FakeProjectRepository();

            var service = new ClientService(clientRepository, projectRepository);

            var client = new Client
            {
                ClientId = 5,
                CompanyName = "Smoke Control"
            };

            clientRepository.Clients.Add(client);

            bool deleted = service.DeleteClient(999);

            Assert.IsFalse(deleted);
            Assert.IsFalse(clientRepository.DeleteCalled);
        }

        //Tests whether deletion can be completed when Client is not assigned to a project. 
        [TestMethod]
        public void DeleteClient_NotAssignedToActiveProject_ReturnsTrue()
        {
            var clientRepository = new FakeClientRepository();
            var projectRepository = new FakeProjectRepository();

            var service = new ClientService(clientRepository, projectRepository);

            var project = new Project
            {
                ClientId = 6,
                ProjectId = 12,
                IsArchived = false
            };

            var client = new Client
            {
                ClientId = 5,
                CompanyName = "Smoke Control"
            };

            clientRepository.Clients.Add(client);
            projectRepository.Projects.Add(project);

            bool deleted = service.DeleteClient(5);

            Assert.IsTrue(deleted);
            Assert.IsTrue(clientRepository.DeleteCalled);
        }

        //Tests whether deletion can be completed when Client is not assigned to an archived project. 
        [TestMethod]
        public void DeleteClient_NotAssignedToArchivedProject_ReturnsTrue()
        {
            var clientRepository = new FakeClientRepository();
            var projectRepository = new FakeProjectRepository();

            var service = new ClientService(clientRepository, projectRepository);

            var project = new Project
            {
                ClientId = 6,
                ProjectId = 12,
                IsArchived = true
            };

            var client = new Client
            {
                ClientId = 5,
                CompanyName = "Smoke Control"
            };

            clientRepository.Clients.Add(client);
            projectRepository.Projects.Add(project);

            bool deleted = service.DeleteClient(5);

            Assert.IsTrue(deleted);
            Assert.IsTrue(clientRepository.DeleteCalled);
        }

        [TestMethod]
        public void RegisterClient_InvalidEmail_ThrowsArgumentException()
        {
            // Arrange
            var clientRepository = new FakeClientRepository();
            var projectRepository = new FakeProjectRepository();
            var clientService = new ClientService(clientRepository, projectRepository);

            var client = new Client
            {
                CompanyName = "Valid Company",
                ContactName = "Valid Contact",
                Email = "invalid-email"
            };

            // Act & Assert
            Assert.ThrowsExactly<ArgumentException>(
                () => clientService.RegisterClient(client));

            Assert.IsFalse(clientRepository.AddCalled);
        }

        [TestMethod]
        public void RegisterClient_PhoneContainsLetters_ThrowsArgumentException()
        {
            // Arrange
            var clientRepository = new FakeClientRepository();
            var projectRepository = new FakeProjectRepository();
            var clientService = new ClientService(clientRepository, projectRepository);

            var client = new Client
            {
                CompanyName = "Valid Company",
                ContactName = "Valid Contact",
                Phone = "123-ABC-4567"
            };

            // Act & Assert
            Assert.ThrowsExactly<ArgumentException>(
                () => clientService.RegisterClient(client));

            Assert.IsFalse(clientRepository.AddCalled);
        }

        [TestMethod]
        public void RegisterClient_WhitespaceEmailAndPhone_ReturnClientId()
        {
            // Arrange
            var clientRepository = new FakeClientRepository();
            var projectRepository = new FakeProjectRepository();
            var clientService = new ClientService(clientRepository, projectRepository);

            var client = new Client
            {
                CompanyName = "Valid Company",
                Email = " ",
                Phone = " "
            };

            // Act
            var returnedId = clientService.RegisterClient(client);

            // Assert
            Assert.IsTrue(clientRepository.AddCalled);
            Assert.AreEqual(12, returnedId);
        }

        [TestMethod]
        public void RegisterClient_FormattedInternationalPhone_PreservesFormatting()
        {
            // Arrange
            var clientRepository = new FakeClientRepository();
            var projectRepository = new FakeProjectRepository();
            var clientService = new ClientService(clientRepository, projectRepository);

            var client = new Client
            {
                CompanyName = "Valid Company",
                Phone = "  +61 (2) 1234-5678"
            };

            // Act
            var returnedId = clientService.RegisterClient(client);

            // Assert
            Assert.IsTrue(clientRepository.AddCalled);
            Assert.AreEqual(12, returnedId);
            Assert.AreEqual("+61 (2) 1234-5678", client.Phone);
        }

        [TestMethod]
        public void UpdateClient_InvalidEmail_ThrowsWithoutUpdating()
        {
            // Arrange
            var clientRepository = new FakeClientRepository();
            var projectRepository = new FakeProjectRepository();
            var clientService = new ClientService(clientRepository, projectRepository);

            var validClient = new Client
            {
                ClientId = 5,
                CompanyName = "Valid Company",
                Email = "valid@example.com"
            };

            clientRepository.Clients.Add(validClient);

            var updatedClient = new Client
            {
                ClientId = 5,
                CompanyName = "Valid Company",
                Email = "invalid-email"
            };

            // Act & Assert
            Assert.ThrowsExactly<ArgumentException>(
                () => clientService.UpdateClient(updatedClient));

            Assert.IsFalse(clientRepository.UpdatedCalled);
        }
    }
}
