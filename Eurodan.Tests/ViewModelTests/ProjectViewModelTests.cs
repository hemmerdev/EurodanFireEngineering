using Eurodan.Core.Enums;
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
    public class ProjectViewModelTests
    {
        private FakeProjectRepository _projectRepository = null!;
        private FakeClientRepository _clientRepository = null!;
        private FakeBuildingRepository _buildingRepository = null!;
        private FakeBuildingClassRepository _buildingClassRepository = null!;
        private FakeTechnicalIssueRepository _issueRepository = null!;
        private ProjectService _projectService = null!;

        [TestInitialize]
        public void Setup()
        {
            _projectRepository = new FakeProjectRepository();
            _clientRepository = new FakeClientRepository();
            _buildingRepository = new FakeBuildingRepository();
            _buildingClassRepository = new FakeBuildingClassRepository();
            _issueRepository = new FakeTechnicalIssueRepository();

            _projectService = new ProjectService(
                _projectRepository,
                _clientRepository,
                _buildingRepository,
                _buildingClassRepository,
                _issueRepository);
        }

        private ProjectViewModel CreateViewModel()
        {
            return new ProjectViewModel(_projectService);
        }

        //HELPERS
        private void SeedLookups()
        {
            _clientRepository.Clients.Add(new Client
            {
                ClientId = 1,
                CompanyName = "This Company"
            });

            _buildingRepository.Buildings.Add(new Building
            {
                BuildingId = 1,
                Name = "This Building",
                Address = "This Place 1, 1234 Somewhere"
            });

            _buildingClassRepository.BuildingClasses.Add(new BuildingClass
            {
                BuildingClassId = 1,
                ClassCode = "1a"
            });

            _issueRepository.Issues.Add(new TechnicalIssue
            {
                TechnicalIssueId = 1,
                Name = "This Issue",
                Description = "This Description"
            });
        }

        private ProjectViewModel CreateValidProjectForm()
        {
            SeedLookups();

            var viewModel = CreateViewModel();

            Assert.IsTrue(viewModel.LoadProjectLookups());

            viewModel.ProjectNumber = "P001";
            viewModel.ProjectName = "This Project";
            viewModel.SelectedClientId = 1;

            viewModel.BuildingOptions[0].IsSelected = true;

            return viewModel;
        }

        private Project SeedExistingProject()
        {
            SeedLookups();

            var project = new Project
            {
                ProjectId = 1,
                ProjectNumber = "P001",
                ProjectName = "Original Project",
                ClientId = 1,

                ProjectManager = "This Manager",
                BuildingSurveyor = "This Surveyor",
                Comments = "This Comment",

                FeeProposalStatus = FeeProposalStatus.Approved,
                PbdbStatus = CompletionStatus.Completed,
                FserStatus = CompletionStatus.NotCompleted,

                FeeProposal = 1234.56m,
                InvoicedAmount = 1000.50m,
                OutstandingAmount = 234.06m,

                PaymentDueDate = new DateOnly(2027, 1, 15),

                Buildings = new List<Building>
        {
            _buildingRepository.Buildings[0]
        },

                BuildingClasses = new List<BuildingClass>
        {
            _buildingClassRepository.BuildingClasses[0]
        },

                TechnicalIssues = new List<TechnicalIssue>
        {
            _issueRepository.Issues[0]
        }
            };

            _projectRepository.Projects.Add(project);

            return project;
        }

        //COMMAND AVAILABILITY
        [TestMethod]
        public void SaveProjectCommand_WhenProjectNumberIsEmpty_CannotExecute()
        {
            //Arrange
            var viewModel = CreateValidProjectForm();

            //Act
            viewModel.ProjectNumber = string.Empty;

            //Assert
            Assert.IsFalse(viewModel.SaveProjectCommand.CanExecute(null));
        }

        [TestMethod]
        public void SaveProjectCommand_WhenProjectNameIsEmpty_CannotExecute()
        {
            //Arrange
            var viewModel = CreateValidProjectForm();

            //Act
            viewModel.ProjectName = string.Empty;

            //Assert
            Assert.IsFalse(viewModel.SaveProjectCommand.CanExecute(null));
        }

        [TestMethod]
        public void SaveProjectCommand_WhenNoClientSelected_CannotExecute()
        {
            //Arrange
            var viewModel = CreateValidProjectForm();

            //Act
            viewModel.SelectedClientId = null;

            //Assert
            Assert.IsFalse(viewModel.SaveProjectCommand.CanExecute(null));
        }

        [TestMethod]
        public void SaveProjectCommand_WhenNoBuildingSelected_CannotExecute()
        {
            //Arrange
            var viewModel = CreateValidProjectForm();

            //Act
            viewModel.BuildingOptions[0].IsSelected = false;

            //Assert
            Assert.IsFalse(viewModel.SaveProjectCommand.CanExecute(null));
        }

        [TestMethod]
        public void SaveProjectCommand_WhenRequiredInformationProvided_CanExecute()
        {
            //Arrange
            var viewModel = CreateValidProjectForm();

            //Act & Assert
            Assert.IsTrue(viewModel.SaveProjectCommand.CanExecute(null));
        }

        [TestMethod]
        public void SaveProjectCommand_WhenBuildingSelectionChanges_RaisesCanExecuteChanged()
        {
            //Arrange
            var viewModel = CreateValidProjectForm();

            int eventCount = 0;

            viewModel.SaveProjectCommand.CanExecuteChanged +=
                (sender, e) => eventCount++;

            //Act - Deselect building
            viewModel.BuildingOptions[0].IsSelected = false;

            //Assert
            Assert.AreEqual(1, eventCount);
            Assert.IsFalse(viewModel.SaveProjectCommand.CanExecute(null));

            //Act - Select building
            viewModel.BuildingOptions[0].IsSelected = true;

            //Assert
            Assert.AreEqual(2, eventCount);
            Assert.IsTrue(viewModel.SaveProjectCommand.CanExecute(null));
        }

        //FILTERING & SELECTION
        [TestMethod]
        public void FilteredOptions_WhenSearchTextProvided_ReturnMatchingOptions()
        {
            //Arrange
            SeedLookups();

            _buildingRepository.Buildings.Add(new Building
            {
                BuildingId = 2,
                Name = "Another Building"
            });

            _buildingClassRepository.BuildingClasses.Add(new BuildingClass
            {
                BuildingClassId = 2,
                ClassCode = "2"
            });

            _issueRepository.Issues.Add(new TechnicalIssue
            {
                TechnicalIssueId = 2,
                Name = "Another Issue"
            });

            var viewModel = CreateViewModel();

            Assert.IsTrue(viewModel.LoadProjectLookups());

            //Act
            viewModel.BuildingSearchText = "  THIS  ";
            viewModel.BuildingClassSearchText = "  1A  ";
            viewModel.TechnicalIssueSearchText = "  THIS  ";

            //Assert
            var building = Assert.ContainsSingle(
                viewModel.FilteredBuildingOptions);

            var buildingClass = Assert.ContainsSingle(
                viewModel.FilteredBuildingClassOptions);

            var issue = Assert.ContainsSingle(
                viewModel.FilteredTechnicalIssueOptions);

            Assert.AreEqual("This Building", building.Building.Name);
            Assert.AreEqual("1a", buildingClass.BuildingClass.ClassCode);
            Assert.AreEqual("This Issue", issue.TechnicalIssue.Name);

            //Act - Clear search
            viewModel.BuildingSearchText = string.Empty;
            viewModel.BuildingClassSearchText = string.Empty;
            viewModel.TechnicalIssueSearchText = string.Empty;

            //Assert - All options are visible again
            Assert.HasCount(2, viewModel.FilteredBuildingOptions);
            Assert.HasCount(2, viewModel.FilteredBuildingClassOptions);
            Assert.HasCount(2, viewModel.FilteredTechnicalIssueOptions);
        }

        [TestMethod]
        public void SelectionSummaries_WhenSelectionsChange_DisplayExpectedSummaries()
        {
            //Arrange
            SeedLookups();

            var viewModel = CreateViewModel();

            Assert.IsTrue(viewModel.LoadProjectLookups());

            //Assert - Initial state
            Assert.AreEqual(
                "No buildings selected",
                viewModel.SelectedBuildingsSummary);

            Assert.AreEqual(
                "No building classes selected",
                viewModel.SelectedBuildingClassesSummary);

            Assert.AreEqual(
                "No technical issues selected",
                viewModel.SelectedTechnicalIssuesSummary);

            //Act
            viewModel.BuildingOptions[0].IsSelected = true;
            viewModel.BuildingClassOptions[0].IsSelected = true;
            viewModel.TechnicalIssueOptions[0].IsSelected = true;

            //Assert
            Assert.AreEqual(
                "Selected: This Building",
                viewModel.SelectedBuildingsSummary);

            Assert.AreEqual(
                "Selected: 1a",
                viewModel.SelectedBuildingClassesSummary);

            Assert.AreEqual(
                "Selected: This Issue",
                viewModel.SelectedTechnicalIssuesSummary);
        }

        [TestMethod]
        public void ClearSelectionCommands_WhenExecuted_ClearRespectiveSelections()
        {
            //Arrange
            var viewModel = CreateValidProjectForm();

            viewModel.BuildingClassOptions[0].IsSelected = true;
            viewModel.TechnicalIssueOptions[0].IsSelected = true;

            //Act - Clear buildings
            viewModel.ClearBuildingsSelectionCommand.Execute(null);

            //Assert
            Assert.IsFalse(viewModel.BuildingOptions[0].IsSelected);
            Assert.IsTrue(viewModel.BuildingClassOptions[0].IsSelected);
            Assert.IsTrue(viewModel.TechnicalIssueOptions[0].IsSelected);
            Assert.IsFalse(viewModel.SaveProjectCommand.CanExecute(null));

            //Act - Clear building classes
            viewModel.ClearBuildingClassesSelectionCommand.Execute(null);

            //Assert
            Assert.IsFalse(viewModel.BuildingClassOptions[0].IsSelected);
            Assert.IsTrue(viewModel.TechnicalIssueOptions[0].IsSelected);

            //Act - Clear technical issues
            viewModel.ClearTechnicalIssuesSelectionCommand.Execute(null);

            //Assert
            Assert.IsFalse(viewModel.TechnicalIssueOptions[0].IsSelected);

            Assert.ContainsSingle(viewModel.BuildingOptions);
            Assert.ContainsSingle(viewModel.BuildingClassOptions);
            Assert.ContainsSingle(viewModel.TechnicalIssueOptions);

            Assert.AreEqual(
                "No buildings selected",
                viewModel.SelectedBuildingsSummary);

            Assert.AreEqual(
                "No building classes selected",
                viewModel.SelectedBuildingClassesSummary);

            Assert.AreEqual(
                "No technical issues selected",
                viewModel.SelectedTechnicalIssuesSummary);
        }

        //PROJECT CREATION
        [TestMethod]
        public void SaveProjectCommand_WhenSuccessful_CreatesProjectAndResetsForm()
        {
            //Arrange
            var viewModel = CreateValidProjectForm();

            viewModel.ProjectManager = "This Manager";
            viewModel.BuildingSurveyor = "This Surveyor";
            viewModel.Comments = "This Comment";

            viewModel.SelectedFeeProposalStatus = FeeProposalStatus.Approved;
            viewModel.SelectedPbdbStatus = CompletionStatus.Completed;
            viewModel.SelectedFserStatus = CompletionStatus.NotCompleted;

            viewModel.SelectedPaymentDueDate = new DateTime(2027, 1, 15);

            viewModel.BuildingClassOptions[0].IsSelected = true;
            viewModel.TechnicalIssueOptions[0].IsSelected = true;

            //Act
            viewModel.SaveProjectCommand.Execute(null);

            //Assert - Saved project
            var project = Assert.ContainsSingle(_projectRepository.Projects);

            Assert.IsGreaterThan(0, project.ProjectId);
            Assert.AreEqual("P001", project.ProjectNumber);
            Assert.AreEqual("This Project", project.ProjectName);
            Assert.AreEqual(1, project.ClientId);

            Assert.AreEqual("This Manager", project.ProjectManager);
            Assert.AreEqual("This Surveyor", project.BuildingSurveyor);
            Assert.AreEqual("This Comment", project.Comments);

            Assert.AreEqual(FeeProposalStatus.Approved, project.FeeProposalStatus);
            Assert.AreEqual(CompletionStatus.Completed, project.PbdbStatus);
            Assert.AreEqual(CompletionStatus.NotCompleted, project.FserStatus);

            Assert.AreEqual(new DateOnly(2027, 1, 15), project.PaymentDueDate);

            //Assert - Associations
            var building = Assert.ContainsSingle(project.Buildings);
            var buildingClass = Assert.ContainsSingle(project.BuildingClasses);
            var issue = Assert.ContainsSingle(project.TechnicalIssues);

            Assert.AreEqual(1, building.BuildingId);
            Assert.AreEqual(1, buildingClass.BuildingClassId);
            Assert.AreEqual(1, issue.TechnicalIssueId);

            //Assert - Form and status message
            Assert.AreEqual(string.Empty, viewModel.ProjectNumber);
            Assert.AreEqual(string.Empty, viewModel.ProjectName);
            Assert.IsNull(viewModel.SelectedClientId);
            Assert.IsFalse(viewModel.IsEditMode);

            Assert.IsFalse(viewModel.BuildingOptions[0].IsSelected);
            Assert.IsFalse(viewModel.BuildingClassOptions[0].IsSelected);
            Assert.IsFalse(viewModel.TechnicalIssueOptions[0].IsSelected);

            Assert.IsFalse(viewModel.SaveProjectCommand.CanExecute(null));

            Assert.AreEqual(
                $"Project created successfully with ID: {project.ProjectId}",
                viewModel.StatusMessage);
        }

        [TestMethod]
        public void SaveProjectCommand_WhenAmountsAreValid_ParsesAmountsCorrectly()
        {
            //Arrange
            var viewModel = CreateValidProjectForm();

            viewModel.FeeProposalText = "1,234.56";
            viewModel.InvoicedAmountText = "1000.50";
            viewModel.OutstandingAmountText = "234.06";

            //Act
            viewModel.SaveProjectCommand.Execute(null);

            //Assert
            var project = Assert.ContainsSingle(_projectRepository.Projects);

            Assert.AreEqual(1234.56m, project.FeeProposal);
            Assert.AreEqual(1000.50m, project.InvoicedAmount);
            Assert.AreEqual(234.06m, project.OutstandingAmount);
        }

        [TestMethod]
        public void SaveProjectCommand_WhenAmountsAreEmpty_SavesAmountsAsNull()
        {
            //Arrange
            var viewModel = CreateValidProjectForm();

            viewModel.FeeProposalText = string.Empty;
            viewModel.InvoicedAmountText = null;
            viewModel.OutstandingAmountText = "   ";

            //Act
            viewModel.SaveProjectCommand.Execute(null);

            //Assert
            var project = Assert.ContainsSingle(_projectRepository.Projects);

            Assert.IsNull(project.FeeProposal);
            Assert.IsNull(project.InvoicedAmount);
            Assert.IsNull(project.OutstandingAmount);
        }

        [TestMethod]
        public void SaveProjectCommand_WhenAmountIsInvalid_DisplaysErrorAndDoesNotSave()
        {
            //Arrange
            var viewModel = CreateValidProjectForm();

            viewModel.FeeProposalText = "1234,56";

            //Act
            viewModel.SaveProjectCommand.Execute(null);

            //Assert
            Assert.IsEmpty(_projectRepository.Projects);

            Assert.AreEqual(
                "Invalid Fee proposal amount. Enter a number such as 1234.56 or 1,234.56, using a dot for decimals.",
                viewModel.StatusMessage);

            Assert.AreEqual("1234,56", viewModel.FeeProposalText);
            Assert.AreEqual("P001", viewModel.ProjectNumber);
            Assert.AreEqual("This Project", viewModel.ProjectName);
        }

        [TestMethod]
        public void SaveProjectCommand_WhenServiceValidationFails_DisplaysErrorAndDoesNotSave()
        {
            //Arrange
            var viewModel = CreateValidProjectForm();

            viewModel.ProjectNumber = new string('A', 31);

            //Act
            viewModel.SaveProjectCommand.Execute(null);

            //Assert
            Assert.IsEmpty(_projectRepository.Projects);

            Assert.AreEqual(
                "Error: Project number cannot exceed 30 characters.",
                viewModel.StatusMessage);

            Assert.AreEqual(31, viewModel.ProjectNumber.Length);
            Assert.AreEqual("This Project", viewModel.ProjectName);
            Assert.IsTrue(viewModel.BuildingOptions[0].IsSelected);
        }

        //PROJECT EDITING & UPDATING
        [TestMethod]
        public void LoadProjectForEditing_WhenProjectExists_PopulatesFormAndEnablesEditMode()
        {
            //Arrange
            var project = SeedExistingProject();

            var viewModel = CreateViewModel();

            //Act
            bool result = viewModel.LoadProjectForEditing(project.ProjectId);

            //Assert - Result and edit mode
            Assert.IsTrue(result);
            Assert.IsTrue(viewModel.IsEditMode);

            //Assert - Form properties
            Assert.AreEqual(project.ProjectNumber, viewModel.ProjectNumber);
            Assert.AreEqual(project.ProjectName, viewModel.ProjectName);
            Assert.AreEqual(project.ClientId, viewModel.SelectedClientId);
            Assert.AreEqual(project.ProjectManager, viewModel.ProjectManager);
            Assert.AreEqual(project.BuildingSurveyor, viewModel.BuildingSurveyor);
            Assert.AreEqual(project.Comments, viewModel.Comments);

            //Assert - Statuses
            Assert.AreEqual(
                project.FeeProposalStatus,
                viewModel.SelectedFeeProposalStatus);

            Assert.AreEqual(project.PbdbStatus, viewModel.SelectedPbdbStatus);
            Assert.AreEqual(project.FserStatus, viewModel.SelectedFserStatus);

            //Assert - Monetary formatting and payment date
            Assert.AreEqual("1234.56", viewModel.FeeProposalText);
            Assert.AreEqual("1000.50", viewModel.InvoicedAmountText);
            Assert.AreEqual("234.06", viewModel.OutstandingAmountText);

            Assert.AreEqual(
                new DateTime(2027, 1, 15),
                viewModel.SelectedPaymentDueDate);

            //Assert - Restored selections
            var building = Assert.ContainsSingle(viewModel.BuildingOptions);
            var buildingClass = Assert.ContainsSingle(viewModel.BuildingClassOptions);
            var issue = Assert.ContainsSingle(viewModel.TechnicalIssueOptions);

            Assert.IsTrue(building.IsSelected);
            Assert.IsTrue(buildingClass.IsSelected);
            Assert.IsTrue(issue.IsSelected);

            Assert.IsTrue(viewModel.SaveProjectCommand.CanExecute(null));
        }

        [TestMethod]
        public void LoadProjectForEditing_WhenProjectDoesNotExist_DisplaysErrorAndReturnsFalse()
        {
            //Arrange
            var viewModel = CreateViewModel();

            //Act
            bool result = viewModel.LoadProjectForEditing(999);

            //Assert
            Assert.IsFalse(result);
            Assert.IsFalse(viewModel.IsEditMode);

            Assert.AreEqual(
                "Project could not be found.",
                viewModel.StatusMessage);

            Assert.IsFalse(viewModel.SaveProjectCommand.CanExecute(null));
        }

        [TestMethod]
        public void SaveProjectCommand_WhenEditingProject_UpdatesProjectAndRaisesProjectUpdated()
        {
            //Arrange
            var project = SeedExistingProject();
            int originalProjectId = project.ProjectId;

            var viewModel = CreateViewModel();

            Assert.IsTrue(
                viewModel.LoadProjectForEditing(originalProjectId));

            viewModel.ProjectName = "Updated Project";
            viewModel.ProjectManager = "Updated Manager";
            viewModel.FeeProposalText = "2,500.00";

            int eventCount = 0;
            int? updatedProjectId = null;

            viewModel.ProjectUpdated += (sender, id) =>
            {
                eventCount++;
                updatedProjectId = id;
            };

            //Act
            viewModel.SaveProjectCommand.Execute(null);

            //Assert - Repository
            var updatedProject = Assert.ContainsSingle(
                _projectRepository.Projects);

            Assert.AreEqual(originalProjectId, updatedProject.ProjectId);
            Assert.AreEqual("P001", updatedProject.ProjectNumber);
            Assert.AreEqual("Updated Project", updatedProject.ProjectName);
            Assert.AreEqual("Updated Manager", updatedProject.ProjectManager);
            Assert.AreEqual(2500.00m, updatedProject.FeeProposal);
            Assert.AreEqual(1, updatedProject.ClientId);

            //Assert - Preserved associations
            var building = Assert.ContainsSingle(updatedProject.Buildings);
            var buildingClass = Assert.ContainsSingle(updatedProject.BuildingClasses);
            var issue = Assert.ContainsSingle(updatedProject.TechnicalIssues);

            Assert.AreEqual(1, building.BuildingId);
            Assert.AreEqual(1, buildingClass.BuildingClassId);
            Assert.AreEqual(1, issue.TechnicalIssueId);

            //Assert - Event
            Assert.AreEqual(1, eventCount);
            Assert.AreEqual(originalProjectId, updatedProjectId);

            //Assert - Form and status message
            Assert.IsFalse(viewModel.IsEditMode);
            Assert.AreEqual(string.Empty, viewModel.ProjectNumber);
            Assert.AreEqual(string.Empty, viewModel.ProjectName);
            Assert.IsNull(viewModel.SelectedClientId);

            Assert.IsFalse(viewModel.SaveProjectCommand.CanExecute(null));

            Assert.AreEqual(
                "Project updated.",
                viewModel.StatusMessage);
        }

        //FORM CLEARING
        [TestMethod]
        public void ClearProjectFormCommand_WhenExecuted_ResetsEntireForm()
        {
            //Arrange
            var project = SeedExistingProject();
            var viewModel = CreateViewModel();

            Assert.IsTrue(
                viewModel.LoadProjectForEditing(project.ProjectId));

            viewModel.BuildingSearchText = "Building";
            viewModel.BuildingClassSearchText = "1a";
            viewModel.TechnicalIssueSearchText = "Issue";

            //Generate a status message through invalid monetary input
            viewModel.FeeProposalText = "1234,56";
            viewModel.SaveProjectCommand.Execute(null);

            Assert.IsFalse(string.IsNullOrEmpty(viewModel.StatusMessage));

            //Act
            viewModel.ClearProjectFormCommand.Execute(null);

            //Assert - General information
            Assert.AreEqual(string.Empty, viewModel.ProjectNumber);
            Assert.AreEqual(string.Empty, viewModel.ProjectName);
            Assert.AreEqual(string.Empty, viewModel.ProjectManager);
            Assert.AreEqual(string.Empty, viewModel.BuildingSurveyor);
            Assert.AreEqual(string.Empty, viewModel.Comments);

            //Assert - Monetary fields
            Assert.AreEqual(string.Empty, viewModel.FeeProposalText);
            Assert.AreEqual(string.Empty, viewModel.InvoicedAmountText);
            Assert.AreEqual(string.Empty, viewModel.OutstandingAmountText);

            //Assert - Statuses and client
            Assert.IsNull(viewModel.SelectedClientId);
            Assert.IsNull(viewModel.SelectedPbdbStatus);
            Assert.IsNull(viewModel.SelectedFserStatus);
            Assert.IsNull(viewModel.SelectedPaymentDueDate);

            Assert.AreEqual(
                FeeProposalStatus.Pending,
                viewModel.SelectedFeeProposalStatus);

            //Assert - Search fields
            Assert.AreEqual(string.Empty, viewModel.BuildingSearchText);
            Assert.AreEqual(string.Empty, viewModel.BuildingClassSearchText);
            Assert.AreEqual(string.Empty, viewModel.TechnicalIssueSearchText);

            //Assert - Selections
            Assert.IsFalse(viewModel.BuildingOptions[0].IsSelected);
            Assert.IsFalse(viewModel.BuildingClassOptions[0].IsSelected);
            Assert.IsFalse(viewModel.TechnicalIssueOptions[0].IsSelected);

            //Assert - Available options are preserved
            Assert.HasCount(1, viewModel.Clients);
            Assert.HasCount(1, viewModel.BuildingOptions);
            Assert.HasCount(1, viewModel.BuildingClassOptions);
            Assert.HasCount(1, viewModel.TechnicalIssueOptions);

            //Assert - Form state
            Assert.AreEqual(string.Empty, viewModel.StatusMessage);
            Assert.IsFalse(viewModel.IsEditMode);
            Assert.IsFalse(viewModel.SaveProjectCommand.CanExecute(null));

            //Assert - Stored project is preserved
            Assert.HasCount(1, _projectRepository.Projects);
        }

        [TestMethod]
        public void ClearFieldCommands_WhenExecuted_ResetRespectiveFields()
        {
            //Arrange
            var viewModel = CreateValidProjectForm();

            var paymentDueDate = new DateTime(2027, 1, 15);

            viewModel.SelectedPbdbStatus = CompletionStatus.Completed;
            viewModel.SelectedFserStatus = CompletionStatus.NotCompleted;
            viewModel.SelectedPaymentDueDate = paymentDueDate;

            //Act - Clear PBDB status
            viewModel.ClearPbdbStatusCommand.Execute(null);

            //Assert
            Assert.IsNull(viewModel.SelectedPbdbStatus);

            Assert.AreEqual(
                CompletionStatus.NotCompleted,
                viewModel.SelectedFserStatus);

            Assert.AreEqual(
                paymentDueDate,
                viewModel.SelectedPaymentDueDate);

            //Act - Clear FSER status
            viewModel.ClearFserStatusCommand.Execute(null);

            //Assert
            Assert.IsNull(viewModel.SelectedFserStatus);

            Assert.AreEqual(
                paymentDueDate,
                viewModel.SelectedPaymentDueDate);

            //Act - Clear payment due date
            viewModel.ClearPaymentDueDateCommand.Execute(null);

            //Assert
            Assert.IsNull(viewModel.SelectedPaymentDueDate);
            Assert.IsNull(viewModel.SelectedPbdbStatus);
            Assert.IsNull(viewModel.SelectedFserStatus);

            Assert.IsTrue(viewModel.SaveProjectCommand.CanExecute(null));
        }

        //LOOKUPS & REFRESH
        [TestMethod]
        public void LoadProjectLookups_WhenDataExists_PopulatesCollections()
        {
            //Arrange
            SeedLookups();

            var viewModel = CreateViewModel();

            //Act
            bool result = viewModel.LoadProjectLookups();

            //Assert - Result
            Assert.IsTrue(result);

            //Assert - Clients
            var client = Assert.ContainsSingle(viewModel.Clients);

            Assert.AreEqual(1, client.ClientId);
            Assert.AreEqual("This Company", client.CompanyName);

            //Assert - Buildings
            var building = Assert.ContainsSingle(viewModel.BuildingOptions);

            Assert.AreEqual(1, building.Building.BuildingId);
            Assert.AreEqual("This Building", building.Building.Name);
            Assert.IsFalse(building.IsSelected);

            //Assert - Building classes
            var buildingClass = Assert.ContainsSingle(viewModel.BuildingClassOptions);

            Assert.AreEqual(1, buildingClass.BuildingClass.BuildingClassId);
            Assert.AreEqual("1a", buildingClass.BuildingClass.ClassCode);
            Assert.IsFalse(buildingClass.IsSelected);

            //Assert - Technical issues
            var issue = Assert.ContainsSingle(viewModel.TechnicalIssueOptions);

            Assert.AreEqual(1, issue.TechnicalIssue.TechnicalIssueId);
            Assert.AreEqual("This Issue", issue.TechnicalIssue.Name);
            Assert.IsFalse(issue.IsSelected);

            //Assert - Form state
            Assert.IsNull(viewModel.SelectedClientId);
            Assert.AreEqual(string.Empty, viewModel.StatusMessage);
        }

        [TestMethod]
        public void Refresh_WhenSelectedOptionsStillExist_PreservesSelectionsWithoutDuplicates()
        {
            //Arrange
            var viewModel = CreateValidProjectForm();

            viewModel.BuildingClassOptions[0].IsSelected = true;
            viewModel.TechnicalIssueOptions[0].IsSelected = true;

            _buildingRepository.Buildings[0] = new Building
            {
                BuildingId = 1,
                Name = "Renamed Building",
                Address = "Updated Address"
            };

            //Act
            viewModel.Refresh();

            //Assert - Collections
            Assert.HasCount(1, viewModel.Clients);
            Assert.HasCount(1, viewModel.BuildingOptions);
            Assert.HasCount(1, viewModel.BuildingClassOptions);
            Assert.HasCount(1, viewModel.TechnicalIssueOptions);

            //Assert - Preserved selections
            Assert.AreEqual(1, viewModel.SelectedClientId);
            Assert.IsTrue(viewModel.BuildingOptions[0].IsSelected);
            Assert.IsTrue(viewModel.BuildingClassOptions[0].IsSelected);
            Assert.IsTrue(viewModel.TechnicalIssueOptions[0].IsSelected);

            //Assert - Updated building data
            Assert.AreEqual(
                "Renamed Building",
                viewModel.BuildingOptions[0].Building.Name);

            Assert.AreEqual(
                "Selected: Renamed Building",
                viewModel.SelectedBuildingsSummary);

            //Assert - Preserved form state
            Assert.AreEqual("P001", viewModel.ProjectNumber);
            Assert.AreEqual("This Project", viewModel.ProjectName);
            Assert.IsTrue(viewModel.SaveProjectCommand.CanExecute(null));
            Assert.AreEqual(string.Empty, viewModel.StatusMessage);
        }

        [TestMethod]
        public void Refresh_WhenSelectedOptionsNoLongerExist_RemovesOutdatedSelections()
        {
            //Arrange
            var viewModel = CreateValidProjectForm();

            viewModel.BuildingClassOptions[0].IsSelected = true;
            viewModel.TechnicalIssueOptions[0].IsSelected = true;

            //Simulate records being removed elsewhere
            _clientRepository.Clients.Clear();
            _buildingRepository.Buildings.Clear();
            _buildingClassRepository.BuildingClasses.Clear();
            _issueRepository.Issues.Clear();

            //Add replacement records
            _clientRepository.Clients.Add(new Client
            {
                ClientId = 2,
                CompanyName = "Another Company"
            });

            _buildingRepository.Buildings.Add(new Building
            {
                BuildingId = 2,
                Name = "Another Building",
                Address = "Another Address"
            });

            _buildingClassRepository.BuildingClasses.Add(new BuildingClass
            {
                BuildingClassId = 2,
                ClassCode = "2"
            });

            _issueRepository.Issues.Add(new TechnicalIssue
            {
                TechnicalIssueId = 2,
                Name = "Another Issue"
            });

            //Act
            viewModel.Refresh();

            //Assert - Replacement records
            var client = Assert.ContainsSingle(viewModel.Clients);
            var building = Assert.ContainsSingle(viewModel.BuildingOptions);
            var buildingClass = Assert.ContainsSingle(viewModel.BuildingClassOptions);
            var issue = Assert.ContainsSingle(viewModel.TechnicalIssueOptions);

            Assert.AreEqual(2, client.ClientId);
            Assert.AreEqual(2, building.Building.BuildingId);
            Assert.AreEqual(2, buildingClass.BuildingClass.BuildingClassId);
            Assert.AreEqual(2, issue.TechnicalIssue.TechnicalIssueId);

            //Assert - Outdated selections are removed
            Assert.IsNull(viewModel.SelectedClientId);
            Assert.IsFalse(building.IsSelected);
            Assert.IsFalse(buildingClass.IsSelected);
            Assert.IsFalse(issue.IsSelected);

            //Assert - Selection summaries
            Assert.AreEqual(
                "No buildings selected",
                viewModel.SelectedBuildingsSummary);

            Assert.AreEqual(
                "No building classes selected",
                viewModel.SelectedBuildingClassesSummary);

            Assert.AreEqual(
                "No technical issues selected",
                viewModel.SelectedTechnicalIssuesSummary);

            //Assert - Preserved form state
            Assert.AreEqual("P001", viewModel.ProjectNumber);
            Assert.AreEqual("This Project", viewModel.ProjectName);

            Assert.IsFalse(viewModel.SaveProjectCommand.CanExecute(null));
            Assert.AreEqual(string.Empty, viewModel.StatusMessage);
        }
    }
}
