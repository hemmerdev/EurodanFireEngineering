using Eurodan.Core.Models;
using Eurodan.Core.Services;
using Eurodan.Tests.Fakes;
using Eurodan.WPF.ViewModels;

namespace Eurodan.Tests.ViewModelTests
{
    [TestClass]
    public class BuildingViewModelTests
    {
        private FakeBuildingRepository _buildingRepository = null!;
        private FakeProjectRepository _projectRepository = null!;
        private FakeConfirmationService _confirmationService = null!;
        private BuildingService _buildingService = null!;

        [TestInitialize]
        public void Setup()
        {
            _buildingRepository = new FakeBuildingRepository();
            _projectRepository = new FakeProjectRepository();
            _confirmationService = new FakeConfirmationService();

            _buildingService = new BuildingService(
                _buildingRepository,
                _projectRepository);
        }

        private BuildingViewModel CreateViewModel()
        {
            return new BuildingViewModel(
                _buildingService,
                _confirmationService);
        }

        private Building CreateBuilding(
            int id = 1,
            string name = "This Building",
            string address = "This Place 1, 1234 Somewhere")
        {
            return new Building
            {
                BuildingId = id,
                Name = name,
                Address = address
            };
        }

        //INITIALIZATION & SELECTION
        [TestMethod]
        public void Constructor_WhenBuildingsExist_LoadsBuildings()
        {
            //Arrange
            var building = CreateBuilding();

            _buildingRepository.Buildings.Add(building);

            //Act
            var viewModel = CreateViewModel();

            //Assert
            var loadedBuilding = Assert.ContainsSingle(viewModel.Buildings);

            Assert.AreEqual(building.BuildingId, loadedBuilding.BuildingId);
            Assert.AreEqual(building.Name, loadedBuilding.Name);
            Assert.AreEqual(building.Address, loadedBuilding.Address);
        }

        [TestMethod]
        public void SelectedBuilding_WhenBuildingSelected_PopulatesFieldsAndEnablesEditMode()
        {
            //Arrange
            var building = CreateBuilding();
            var viewModel = CreateViewModel();

            //Act
            viewModel.SelectedBuilding = building;

            //Assert
            Assert.AreEqual(building.Name, viewModel.Name);
            Assert.AreEqual(building.Address, viewModel.Address);
            Assert.IsTrue(viewModel.IsEditMode);
        }

        [TestMethod]
        public void SelectedBuilding_WhenDeselected_ClearsFieldsAndDisablesEditMode()
        {
            //Arrange
            var building = CreateBuilding();
            var viewModel = CreateViewModel();

            viewModel.SelectedBuilding = building;

            //Act
            viewModel.SelectedBuilding = null;

            //Assert
            Assert.IsNull(viewModel.SelectedBuilding);
            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.AreEqual(string.Empty, viewModel.Address);
            Assert.IsFalse(viewModel.IsEditMode);
        }

        [TestMethod]
        public void Name_WhenValueChanged_RaisesPropertyChanged()
        {
            //Arrange
            var viewModel = CreateViewModel();

            bool propertyChangedCalled = false;

            viewModel.PropertyChanged += (sender, e) =>
            {
                if (nameof(viewModel.Name) == e.PropertyName)
                {
                    propertyChangedCalled = true;
                }
            };

            //Act
            viewModel.Name = "This Name";

            //Assert
            Assert.IsTrue(propertyChangedCalled);
        }

        [TestMethod]
        public void Name_WhenValueUnchanged_DoesNotRaisePropertyChanged()
        {
            //Arrange
            var viewModel = CreateViewModel();

            bool propertyChangedCalled = false;

            viewModel.Name = "This Name";

            viewModel.PropertyChanged += (sender, e) =>
            {
                if (nameof(viewModel.Name) == e.PropertyName)
                {
                    propertyChangedCalled = true;
                }
            };

            //Act
            viewModel.Name = "This Name";

            //Assert
            Assert.IsFalse(propertyChangedCalled);
        }

        //COMMAND AVAILABILITY
        [TestMethod]
        public void Commands_WhenNoBuildingSelected_HaveExpectedAvailability()
        {
            //Arrange
            var viewModel = CreateViewModel();

            viewModel.Name = "This Name";
            viewModel.Address = "This Place 1, 1234 Somewhere";

            //Act & Assert
            Assert.IsTrue(viewModel.RegisterBuildingCommand.CanExecute(null));
            Assert.IsFalse(viewModel.UpdateBuildingCommand.CanExecute(null));
            Assert.IsFalse(viewModel.DeleteBuildingCommand.CanExecute(null));
            Assert.IsTrue(viewModel.ClearBuildingFormCommand.CanExecute(null));
        }

        [TestMethod]
        public void Commands_WhenBuildingSelected_HaveExpectedAvailability()
        {
            //Arrange
            var building = CreateBuilding();
            var viewModel = CreateViewModel();

            //Act
            viewModel.SelectedBuilding = building;

            //Assert
            Assert.IsFalse(viewModel.RegisterBuildingCommand.CanExecute(null));
            Assert.IsFalse(viewModel.UpdateBuildingCommand.CanExecute(null));
            Assert.IsTrue(viewModel.DeleteBuildingCommand.CanExecute(null));
            Assert.IsTrue(viewModel.ClearBuildingFormCommand.CanExecute(null));
        }

        [TestMethod]
        public void SelectedBuilding_WhenSelectionChanges_RaisesCanExecuteChanged()
        {
            //Arrange
            var building = CreateBuilding();
            var viewModel = CreateViewModel();

            int registerEventCount = 0;
            int updateEventCount = 0;
            int deleteEventCount = 0;

            viewModel.RegisterBuildingCommand.CanExecuteChanged +=
                (sender, e) => registerEventCount++;

            viewModel.UpdateBuildingCommand.CanExecuteChanged +=
                (sender, e) => updateEventCount++;

            viewModel.DeleteBuildingCommand.CanExecuteChanged +=
                (sender, e) => deleteEventCount++;

            //Act - Select building
            viewModel.SelectedBuilding = building;

            //Assert
            Assert.IsGreaterThan(0, registerEventCount);
            Assert.IsGreaterThan(0, updateEventCount);
            Assert.IsGreaterThan(0, deleteEventCount);

            //Reset event counters
            registerEventCount = 0;
            updateEventCount = 0;
            deleteEventCount = 0;

            //Act - Deselect building
            viewModel.SelectedBuilding = null;

            //Assert
            Assert.IsGreaterThan(0, registerEventCount);
            Assert.IsGreaterThan(0, updateEventCount);
            Assert.IsGreaterThan(0, deleteEventCount);
        }

        //CLEAR BUILDING FORM
        [TestMethod]
        public void ClearBuildingFormCommand_WhenExecuted_ResetsForm()
        {
            //Arrange
            var building = CreateBuilding();
            var viewModel = CreateViewModel();

            viewModel.SelectedBuilding = building;
            
            _confirmationService.ConfirmResult = false;
            viewModel.DeleteBuildingCommand.Execute(null);

            Assert.IsFalse(string.IsNullOrEmpty(viewModel.StatusMessage));

            //Act
            viewModel.ClearBuildingFormCommand.Execute(null);

            //Assert
            Assert.IsNull(viewModel.SelectedBuilding);
            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.AreEqual(string.Empty, viewModel.Address);
            Assert.AreEqual(string.Empty, viewModel.StatusMessage);
            Assert.IsFalse(viewModel.IsEditMode);
        }

        //REGISTER_BUILDING_COMMAND
        [TestMethod]
        public void RegisterBuildingCommand_WhenSuccessful_RegistersBuildingAndRefreshesList()
        {
            //Arrange
            var viewModel = CreateViewModel();

            viewModel.Name = "This Building";
            viewModel.Address = "This Place 1, 1234 Somewhere";

            //Act
            viewModel.RegisterBuildingCommand.Execute(null);

            //Assert - Repository
            Assert.IsTrue(_buildingRepository.AddCalled);

            var registeredBuilding = Assert.ContainsSingle(_buildingRepository.Buildings);

            Assert.AreEqual(42, registeredBuilding.BuildingId);
            Assert.AreEqual("This Building", registeredBuilding.Name);
            Assert.AreEqual("This Place 1, 1234 Somewhere", registeredBuilding.Address);

            //Assert - Refreshed collection
            var loadedBuilding = Assert.ContainsSingle(viewModel.Buildings);

            Assert.AreEqual(42, loadedBuilding.BuildingId);
            Assert.AreEqual("This Building", loadedBuilding.Name);
            Assert.AreEqual("This Place 1, 1234 Somewhere", loadedBuilding.Address);

            //Assert - Form and status message
            Assert.IsNull(viewModel.SelectedBuilding);
            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.AreEqual(string.Empty, viewModel.Address);
            Assert.IsFalse(viewModel.IsEditMode);
            Assert.AreEqual("New building registered. ID: 42", viewModel.StatusMessage);
        }

        [TestMethod]
        public void RegisterBuildingCommand_WhenNameIsEmpty_DisplaysValidationError()
        {
            //Arrange
            var viewModel = CreateViewModel();

            viewModel.Name = string.Empty;
            viewModel.Address = "This Place 1, 1234 Somewhere";

            var exception = Assert.ThrowsExactly<ArgumentException>(() =>
                _buildingService.RegisterBuilding(new Building
                {
                    Name = viewModel.Name,
                    Address = viewModel.Address
                }));

            //Act
            viewModel.RegisterBuildingCommand.Execute(null);

            //Assert
            Assert.IsFalse(_buildingRepository.AddCalled);
            Assert.IsEmpty(_buildingRepository.Buildings);
            Assert.IsEmpty(viewModel.Buildings);
            Assert.AreEqual(exception.Message, viewModel.StatusMessage);
        }

        //UPDATE_BUILDING_COMMAND
        [TestMethod]
        public void UpdateBuildingCommand_WhenSuccessful_UpdatesBuildingAndRefreshesList()
        {
            //Arrange
            var building = CreateBuilding(
                name: "Original Building",
                address: "Original Address");

            _buildingRepository.Buildings.Add(building);

            var viewModel = CreateViewModel();

            viewModel.SelectedBuilding = building;
            viewModel.Name = "Updated Building";
            viewModel.Address = "Updated Address";

            //Act
            viewModel.UpdateBuildingCommand.Execute(null);

            //Assert - Repository
            Assert.IsTrue(_buildingRepository.UpdateCalled);

            var updatedBuilding = Assert.ContainsSingle(_buildingRepository.Buildings);

            Assert.AreEqual(1, updatedBuilding.BuildingId);
            Assert.AreEqual("Updated Building", updatedBuilding.Name);
            Assert.AreEqual("Updated Address", updatedBuilding.Address);

            //Assert - Refreshed collection
            var loadedBuilding = Assert.ContainsSingle(viewModel.Buildings);

            Assert.AreEqual(1, loadedBuilding.BuildingId);
            Assert.AreEqual("Updated Building", loadedBuilding.Name);
            Assert.AreEqual("Updated Address", loadedBuilding.Address);

            //Assert - Form and status message
            Assert.IsNull(viewModel.SelectedBuilding);
            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.AreEqual(string.Empty, viewModel.Address);
            Assert.IsFalse(viewModel.IsEditMode);
            Assert.AreEqual("Building updated successfully.", viewModel.StatusMessage);
        }



        //DELETE_BUILDING_COMMAND
        [TestMethod]
        public void DeleteBuildingCommand_WhenSuccessful_DeletesBuildingAndRefreshesList()
        {
            //Arrange
            var building = CreateBuilding();

            _buildingRepository.Buildings.Add(building);
            _confirmationService.ConfirmResult = true;

            var viewModel = CreateViewModel();

            viewModel.SelectedBuilding = building;

            //Act
            viewModel.DeleteBuildingCommand.Execute(null);

            //Assert - Repository and collection
            Assert.IsTrue(_confirmationService.ConfirmCalled);
            Assert.IsTrue(_buildingRepository.DeleteCalled);
            Assert.IsEmpty(_buildingRepository.Buildings);
            Assert.IsEmpty(viewModel.Buildings);

            //Assert - Form and status message
            Assert.IsNull(viewModel.SelectedBuilding);
            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.AreEqual(string.Empty, viewModel.Address);
            Assert.IsFalse(viewModel.IsEditMode);
            Assert.AreEqual("This Building deleted successfully.", viewModel.StatusMessage);
        }

        [TestMethod]
        public void DeleteBuildingCommand_WhenConfirmationCancelled_DoesNotDeleteBuilding()
        {
            //Arrange
            var building = CreateBuilding();

            _buildingRepository.Buildings.Add(building);
            _confirmationService.ConfirmResult = false;

            var viewModel = CreateViewModel();

            viewModel.SelectedBuilding = building;

            //Act
            viewModel.DeleteBuildingCommand.Execute(null);

            //Assert - Confirmation
            Assert.IsTrue(_confirmationService.ConfirmCalled);
            Assert.AreEqual(
                "Are you sure you want to delete building: This Building?",
                _confirmationService.LastMessage);
            Assert.AreEqual("Delete Building", _confirmationService.LastTitle);

            //Assert - Repository and collection
            Assert.IsFalse(_buildingRepository.DeleteCalled);
            Assert.HasCount(1, _buildingRepository.Buildings);
            Assert.HasCount(1, viewModel.Buildings);

            //Assert - Form and status message
            Assert.AreEqual(building, viewModel.SelectedBuilding);
            Assert.IsTrue(viewModel.IsEditMode);
            Assert.AreEqual("Building deletion cancelled.", viewModel.StatusMessage);
        }

        [TestMethod]
        public void DeleteBuildingCommand_WhenBuildingIsAssociatedWithProject_DisplaysError()
        {
            //Arrange
            var building = CreateBuilding();

            var project = new Project
            {
                ProjectId = 1
            };

            project.Buildings.Add(building);

            _buildingRepository.Buildings.Add(building);
            _projectRepository.Projects.Add(project);
            _confirmationService.ConfirmResult = true;

            var viewModel = CreateViewModel();

            viewModel.SelectedBuilding = building;

            var exception = Assert.ThrowsExactly<InvalidOperationException>(() =>
                _buildingService.DeleteBuilding(building.BuildingId));

            //Act
            viewModel.DeleteBuildingCommand.Execute(null);

            //Assert - Repository and collection
            Assert.IsTrue(_confirmationService.ConfirmCalled);
            Assert.IsFalse(_buildingRepository.DeleteCalled);
            Assert.HasCount(1, _buildingRepository.Buildings);
            Assert.HasCount(1, viewModel.Buildings);

            //Assert - Form and status message
            Assert.AreEqual(building, viewModel.SelectedBuilding);
            Assert.IsTrue(viewModel.IsEditMode);
            Assert.AreEqual(exception.Message, viewModel.StatusMessage);
        }

        //REFRESH
        [TestMethod]
        public void Refresh_WhenExecuted_ResetsFormAndReloadsBuildings()
        {
            //Arrange
            var originalBuilding = CreateBuilding(
                name: "Original Building",
                address: "Original Address");

            _buildingRepository.Buildings.Add(originalBuilding);

            var viewModel = CreateViewModel();

            viewModel.SelectedBuilding = originalBuilding;
            
            _confirmationService.ConfirmResult = false;
            viewModel.DeleteBuildingCommand.Execute(null);

            Assert.IsFalse(string.IsNullOrEmpty(viewModel.StatusMessage));

            var newBuilding = CreateBuilding(
                id: 2,
                name: "New Building",
                address: "New Address");

            _buildingRepository.Buildings.Clear();
            _buildingRepository.Buildings.Add(newBuilding);

            //Act
            viewModel.Refresh();

            //Assert - Refreshed collection
            var loadedBuilding = Assert.ContainsSingle(viewModel.Buildings);

            Assert.AreEqual(2, loadedBuilding.BuildingId);
            Assert.AreEqual("New Building", loadedBuilding.Name);
            Assert.AreEqual("New Address", loadedBuilding.Address);

            //Assert - Form
            Assert.IsNull(viewModel.SelectedBuilding);
            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.AreEqual(string.Empty, viewModel.Address);
            Assert.AreEqual(string.Empty, viewModel.StatusMessage);
            Assert.IsFalse(viewModel.IsEditMode);
        }
    }
}
