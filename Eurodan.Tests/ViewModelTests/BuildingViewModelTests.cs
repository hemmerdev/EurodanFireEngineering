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

        //INITIALIZATION & SELECTION
        [TestMethod]
        public void Constructor_WhenBuildingsExist_LoadsBuildings()
        {
            var building = new Building
            {
                BuildingId = 1,
                Name = "This Building",
            };

            _buildingRepository.Buildings.Add(building);

            var viewModel = CreateViewModel();

            var loadedBuilding = Assert.ContainsSingle(viewModel.Buildings);

            Assert.AreEqual(building.BuildingId, loadedBuilding.BuildingId);
            Assert.AreEqual(building.Name, loadedBuilding.Name);
        }

        [TestMethod]
        public void SelectedBuilding_WhenBuildingSelected_PopulatesFieldsEnablesEditMode()
        {
            var building = new Building
            {
                BuildingId = 1,
                Name = "This Building",
            };

            var viewModel = CreateViewModel();

            viewModel.SelectedBuilding = building;

            Assert.AreEqual(building.Name, viewModel?.Name);
            Assert.IsTrue(viewModel?.IsEditMode);
        }

        [TestMethod]
        public void SelectedBuilding_WhenDeselected_ClearsFieldsDisablesEditMode()
        {
            var building = new Building
            {
                BuildingId = 1,
                Name = "This Building",
                Address = "This Place 1, 1234 Somewhere"
            };

            var viewModel = CreateViewModel();

            viewModel.SelectedBuilding = building;

            viewModel.SelectedBuilding = null;

            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.AreEqual(string.Empty, viewModel.Address);
            Assert.IsFalse(viewModel.IsEditMode);
        }

        [TestMethod]
        public void Name_WhenValueChanged_RaisesPropertyChanged()
        {
            var viewModel = CreateViewModel();

            bool propertyChangedCalled = false;

            viewModel.PropertyChanged += (sender, e) =>
            {
                if (nameof(viewModel.Name) == e.PropertyName)
                {
                    propertyChangedCalled = true;
                }
            };

            viewModel.Name = "This Name";

            Assert.IsTrue(propertyChangedCalled);
        }

        [TestMethod]
        public void Name_WhenValueUnChanged_DoesNotRaisePropertyChanged()
        {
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

            viewModel.Name = "This Name";

            Assert.IsFalse(propertyChangedCalled);
        }

        //COMMAND AVAILABILITY

        [TestMethod]
        public void Commands_WhenNoBuildingSelected_HaveExceptedAvailability()
        {
            var viewModel = CreateViewModel();

            viewModel.Name = "This Name";
            viewModel.Address = "This Place 1, 1234 Somewhere";

            Assert.IsTrue(viewModel.RegisterBuildingCommand.CanExecute(null));
            Assert.IsFalse(viewModel.UpdateBuildingCommand.CanExecute(null));
            Assert.IsFalse(viewModel.DeleteBuildingCommand.CanExecute(null));
            Assert.IsTrue(viewModel.ClearBuildingFormCommand.CanExecute(null));
        }

        [TestMethod]
        public void Commands_WhenBuildingSelected_HaveExpectedAvailability()
        {
            var building = new Building
            {
                BuildingId = 1,
                Name = "This Building",
                Address = "This Place 1, 1234 Somewhere"
            };

            var viewModel = CreateViewModel();

            viewModel.SelectedBuilding = building;

            Assert.IsFalse(viewModel.RegisterBuildingCommand.CanExecute(null));
            Assert.IsTrue(viewModel.UpdateBuildingCommand.CanExecute(null));
            Assert.IsTrue(viewModel.DeleteBuildingCommand.CanExecute(null));
            Assert.IsTrue(viewModel.ClearBuildingFormCommand.CanExecute(null));
        }

        [TestMethod]
        public void SelectedBuilding_WhenSelectionChanges_RaisesCanExecuteChanged()
        {
            var building = new Building
            {
                BuildingId = 1,
                Name = "This Building",
                Address = "This Place 1, 1234 Somewhere"
            };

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

            viewModel.SelectedBuilding = building;

            Assert.AreEqual(1, registerEventCount);
            Assert.AreEqual(1, updateEventCount);
            Assert.AreEqual(1, deleteEventCount);

            viewModel.SelectedBuilding = null;

            Assert.AreEqual(2, registerEventCount);
            Assert.AreEqual(2, updateEventCount);
            Assert.AreEqual(2, deleteEventCount);
        }

        //CLEAR BUILDING FORM
        [TestMethod]
        public void ClearBuildingFormCommand_WhenExecuted_ResetsForm()
        {
            var building = new Building
            {
                BuildingId = 1,
                Name = "This Building",
                Address = "This Place 1, 1234 Somewhere"
            };

            var viewModel = CreateViewModel();

            viewModel.SelectedBuilding = building;
            viewModel.StatusMessage = "Previous status message";

            viewModel.ClearBuildingFormCommand.Execute(null);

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
            var viewModel = CreateViewModel();

            viewModel.Name = "This Building";
            viewModel.Address = "This Place 1, 1234 Somewhere";

            viewModel.RegisterBuildingCommand.Execute(null);

            Assert.IsTrue(_buildingRepository.AddCalled);
            Assert.ContainsSingle(_buildingRepository.Buildings);

            Assert.AreEqual("This Building", _buildingRepository.Buildings[0].Name);
            Assert.AreEqual("This Place 1, 1234 Somewhere", _buildingRepository.Buildings[0].Address);

            Assert.ContainsSingle(viewModel.Buildings);
            Assert.AreEqual(42, viewModel.Buildings[0].BuildingId);

            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.AreEqual(string.Empty, viewModel.Address);
            Assert.IsNull(viewModel.SelectedBuilding);
            Assert.IsFalse(viewModel.IsEditMode);
            Assert.AreEqual("New building registered. ID: 42", viewModel.StatusMessage);
        }

        [TestMethod]
        public void RegisterBuildingCommand_WhenNameIsEmpty_DisplaysValidationError()
        {
            var viewModel = CreateViewModel();

            viewModel.Name = string.Empty;
            viewModel.Address = "This Place 1, 1234 Somewhere";

            var exception = Assert.ThrowsExactly<ArgumentException>(() =>
                _buildingService.RegisterBuilding(new Building
                {
                    Name = viewModel.Name,
                    Address = viewModel.Address
                }));

            viewModel.RegisterBuildingCommand.Execute(null);

            Assert.IsFalse(_buildingRepository.AddCalled);
            Assert.IsEmpty(_buildingRepository.Buildings);
            Assert.IsEmpty(viewModel.Buildings);
            Assert.AreEqual(exception.Message, viewModel.StatusMessage);
        }

        //UPDATE_BUILDING_COMMAND
        [TestMethod]
        public void UpdateBuildingCommand_WhenSuccessful_UpdatesBuildingAndRefreshesList()
        {
            var building = new Building
            {
                BuildingId = 1,
                Name = "Original Building",
                Address = "Original Address"
            };

            _buildingRepository.Buildings.Add(building);

            var viewModel = CreateViewModel();

            viewModel.SelectedBuilding = building;
            viewModel.Name = "Updated Building";
            viewModel.Address = "Updated Address";

            viewModel.UpdateBuildingCommand.Execute(null);

            Assert.IsTrue(_buildingRepository.UpdateCalled);
            Assert.ContainsSingle(_buildingRepository.Buildings);

            Assert.AreEqual(1, _buildingRepository.Buildings[0].BuildingId);
            Assert.AreEqual("Updated Building", _buildingRepository.Buildings[0].Name);
            Assert.AreEqual("Updated Address", _buildingRepository.Buildings[0].Address);

            Assert.ContainsSingle(viewModel.Buildings);
            Assert.AreEqual(1, viewModel.Buildings[0].BuildingId);
            Assert.AreEqual("Updated Building", viewModel.Buildings[0].Name);
            Assert.AreEqual("Updated Address", viewModel.Buildings[0].Address);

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
            var building = new Building
            {
                BuildingId = 1,
                Name = "This Building",
                Address = "This Place 1, 1234 Somewhere"
            };

            _buildingRepository.Buildings.Add(building);

            var viewModel = CreateViewModel();

            _confirmationService.ConfirmResult = true;
            viewModel.SelectedBuilding = building;

            viewModel.DeleteBuildingCommand.Execute(null);

            Assert.IsTrue(_buildingRepository.DeleteCalled);
            Assert.IsEmpty(_buildingRepository.Buildings);

            Assert.IsEmpty(viewModel.Buildings);

            Assert.IsNull(viewModel.SelectedBuilding);
            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.AreEqual(string.Empty, viewModel.Address);
            Assert.IsFalse(viewModel.IsEditMode);
            Assert.AreEqual("This Building deleted successfully.", viewModel.StatusMessage);
        }

        [TestMethod]
        public void DeleteBuildingCommand_WhenConfirmationCancelled_DoesNotDeleteBuilding()
        {
            var building = new Building
            {
                BuildingId = 1,
                Name = "This Building",
                Address = "This Place 1, 1234 Somewhere"
            };

            _buildingRepository.Buildings.Add(building);

            var viewModel = CreateViewModel();

            viewModel.SelectedBuilding = building;

            viewModel.DeleteBuildingCommand.Execute(null);

            Assert.IsTrue(_confirmationService.ConfirmCalled);
            Assert.AreEqual(
                "Are you sure you want to delete building: This Building?",
                _confirmationService.LastMessage);
            Assert.AreEqual("Delete Building", _confirmationService.LastTitle);

            Assert.IsFalse(_buildingRepository.DeleteCalled);
            Assert.ContainsSingle(_buildingRepository.Buildings);
            Assert.ContainsSingle(viewModel.Buildings);

            Assert.AreEqual(building, viewModel.SelectedBuilding);
            Assert.IsTrue(viewModel.IsEditMode);
            Assert.AreEqual("Building deletion cancelled.", viewModel.StatusMessage);
        }

        [TestMethod]
        public void DeleteBuildingCommand_WhenBuildingIsAssociatedWithProject_DisplaysError()
        {
            var building = new Building
            {
                BuildingId = 1,
                Name = "This Building",
                Address = "This Place 1, 1234 Somewhere"
            };

            var project = new Project
            {
                ProjectId = 1
            };

            project.Buildings.Add(building);

            _buildingRepository.Buildings.Add(building);
            _projectRepository.Projects.Add(project);

            var viewModel = CreateViewModel();

            _confirmationService.ConfirmResult = true;
            viewModel.SelectedBuilding = building;

            var exception = Assert.ThrowsExactly<InvalidOperationException>(() =>
                _buildingService.DeleteBuilding(building.BuildingId));

            viewModel.DeleteBuildingCommand.Execute(null);

            Assert.IsTrue(_confirmationService.ConfirmCalled);
            Assert.IsFalse(_buildingRepository.DeleteCalled);
            Assert.ContainsSingle(_buildingRepository.Buildings);
            Assert.ContainsSingle(viewModel.Buildings);

            Assert.AreEqual(building, viewModel.SelectedBuilding);
            Assert.IsTrue(viewModel.IsEditMode);
            Assert.AreEqual(exception.Message, viewModel.StatusMessage);
        }

        //REFRESH
        [TestMethod]
        public void Refresh_WhenExecuted_ResetsFormAndReloadsBuildings()
        {
            var originalBuilding = new Building
            {
                BuildingId = 1,
                Name = "Original Building",
                Address = "Original Address"
            };

            _buildingRepository.Buildings.Add(originalBuilding);

            var viewModel = CreateViewModel();

            viewModel.SelectedBuilding = originalBuilding;
            viewModel.StatusMessage = "Previous status message";

            var newBuilding = new Building
            {
                BuildingId = 2,
                Name = "New Building",
                Address = "New Address"
            };

            _buildingRepository.Buildings.Clear();
            _buildingRepository.Buildings.Add(newBuilding);

            viewModel.Refresh();

            Assert.ContainsSingle(viewModel.Buildings);
            Assert.AreEqual(2, viewModel.Buildings[0].BuildingId);
            Assert.AreEqual("New Building", viewModel.Buildings[0].Name);
            Assert.AreEqual("New Address", viewModel.Buildings[0].Address);

            Assert.IsNull(viewModel.SelectedBuilding);
            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.AreEqual(string.Empty, viewModel.Address);
            Assert.AreEqual(string.Empty, viewModel.StatusMessage);
            Assert.IsFalse(viewModel.IsEditMode);
        }
    }
}
