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
    public class TechnicalIssueViewModelTests
    {
        private FakeTechnicalIssueRepository _issueRepository = null!;
        private FakeProjectRepository _projectRepository = null!;
        private FakeConfirmationService _confirmationService = null!;
        private TechnicalIssueService _technicalIssueService = null!;

        [TestInitialize]
        public void Setup()
        {
            _issueRepository = new FakeTechnicalIssueRepository();
            _projectRepository = new FakeProjectRepository();
            _confirmationService = new FakeConfirmationService();

            _technicalIssueService = new TechnicalIssueService(
                _issueRepository,
                _projectRepository);
        }

        private TechnicalIssueViewModel CreateViewModel()
        {
            return new TechnicalIssueViewModel(
                _technicalIssueService,
                _confirmationService);
        }

        private TechnicalIssue CreateIssue(
            int id = 1,
            string name = "This Issue",
            string? description = "This Description")
        {
            return new TechnicalIssue
            {
                TechnicalIssueId = id,
                Name = name,
                Description = description
            };
        }

        //INITIALIZATION & SELECTION
        [TestMethod]
        public void Constructor_WhenIssuesExist_LoadsIssues()
        {
            //Arrange
            var issue = CreateIssue();

            _issueRepository.Issues.Add(issue);

            //Act
            var viewModel = CreateViewModel();

            //Assert
            var loadedIssue = Assert.ContainsSingle(viewModel.TechnicalIssues);

            Assert.AreEqual(issue.TechnicalIssueId, loadedIssue.TechnicalIssueId);
            Assert.AreEqual(issue.Name, loadedIssue.Name);
            Assert.AreEqual(issue.Description, loadedIssue.Description);
        }

        [TestMethod]
        public void SelectedIssue_WhenIssueSelected_PopulatesFieldsAndEnablesEditMode()
        {
            //Arrange
            var issue = CreateIssue();
            var viewModel = CreateViewModel();

            //Act
            viewModel.SelectedIssue = issue;

            //Assert
            Assert.AreEqual(issue.Name, viewModel.Name);
            Assert.AreEqual(issue.Description, viewModel.Description);
            Assert.IsTrue(viewModel.IsEditMode);
        }

        [TestMethod]
        public void SelectedIssue_WhenDeselected_ClearsFieldsAndDisablesEditMode()
        {
            //Arrange
            var issue = CreateIssue();
            var viewModel = CreateViewModel();

            viewModel.SelectedIssue = issue;

            //Act
            viewModel.SelectedIssue = null;

            //Assert
            Assert.IsNull(viewModel.SelectedIssue);
            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.IsNull(viewModel.Description);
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
            viewModel.Name = "New Issue Name";

            //Assert
            Assert.IsTrue(propertyChangedCalled);
        }

        [TestMethod]
        public void Name_WhenValueUnchanged_DoesNotRaisePropertyChanged()
        {
            //Arrange
            var viewModel = CreateViewModel();

            bool propertyChangedCalled = false;

            viewModel.Name = "This Issue";

            viewModel.PropertyChanged += (sender, e) =>
            {
                if (nameof(viewModel.Name) == e.PropertyName)
                {
                    propertyChangedCalled = true;
                }
            };

            //Act
            viewModel.Name = "This Issue";

            //Assert
            Assert.IsFalse(propertyChangedCalled);
        }

        //COMMAND AVAILABILITY
        [TestMethod]
        public void Commands_WhenNoIssueSelected_HaveExpectedAvailability()
        {
            //Arrange
            var viewModel = CreateViewModel();

            viewModel.Name = "This Issue";
            viewModel.Description = "This Description";

            //Act & Assert
            Assert.IsTrue(viewModel.AddIssueCommand.CanExecute(null));
            Assert.IsFalse(viewModel.UpdateIssueCommand.CanExecute(null));
            Assert.IsFalse(viewModel.DeleteIssueCommand.CanExecute(null));
            Assert.IsTrue(viewModel.ClearIssueFormCommand.CanExecute(null));
        }

        [TestMethod]
        public void Commands_WhenIssueSelected_HaveExpectedAvailability()
        {
            //Arrange
            var issue = CreateIssue();
            var viewModel = CreateViewModel();

            //Act
            viewModel.SelectedIssue = issue;

            //Assert
            Assert.IsFalse(viewModel.AddIssueCommand.CanExecute(null));
            Assert.IsTrue(viewModel.UpdateIssueCommand.CanExecute(null));
            Assert.IsTrue(viewModel.DeleteIssueCommand.CanExecute(null));
            Assert.IsTrue(viewModel.ClearIssueFormCommand.CanExecute(null));
        }

        [TestMethod]
        public void SelectedIssue_WhenSelectionChanges_RaisesCanExecuteChanged()
        {
            //Arrange
            var issue = CreateIssue();
            var viewModel = CreateViewModel();

            int addEventCount = 0;
            int updateEventCount = 0;
            int deleteEventCount = 0;

            viewModel.AddIssueCommand.CanExecuteChanged +=
                (sender, e) => addEventCount++;

            viewModel.UpdateIssueCommand.CanExecuteChanged +=
                (sender, e) => updateEventCount++;

            viewModel.DeleteIssueCommand.CanExecuteChanged +=
                (sender, e) => deleteEventCount++;

            //Act - Select issue
            viewModel.SelectedIssue = issue;

            //Assert
            Assert.AreEqual(1, addEventCount);
            Assert.AreEqual(1, updateEventCount);
            Assert.AreEqual(1, deleteEventCount);

            //Act - Deselect issue
            viewModel.SelectedIssue = null;

            //Assert
            Assert.AreEqual(2, addEventCount);
            Assert.AreEqual(2, updateEventCount);
            Assert.AreEqual(2, deleteEventCount);
        }

        //CLEAR ISSUE FORM
        [TestMethod]
        public void ClearIssueFormCommand_WhenExecuted_ResetsForm()
        {
            //Arrange
            var issue = CreateIssue();
            var viewModel = CreateViewModel();

            viewModel.SelectedIssue = issue;
            viewModel.StatusMessage = "Previous status message";

            //Act
            viewModel.ClearIssueFormCommand.Execute(null);

            //Assert
            Assert.IsNull(viewModel.SelectedIssue);
            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.AreEqual(string.Empty, viewModel.Description);
            Assert.AreEqual(string.Empty, viewModel.StatusMessage);
            Assert.IsFalse(viewModel.IsEditMode);
        }

        //ADD_ISSUE_COMMAND
        [TestMethod]
        public void AddIssueCommand_WhenSuccessful_AddsIssueAndRefreshesList()
        {
            //Arrange
            var viewModel = CreateViewModel();

            viewModel.Name = "This Issue";
            viewModel.Description = "This Description";

            //Act
            viewModel.AddIssueCommand.Execute(null);

            //Assert - Repository
            Assert.IsTrue(_issueRepository.AddCalled);

            var addedIssue = Assert.ContainsSingle(_issueRepository.Issues);

            Assert.AreEqual(12, addedIssue.TechnicalIssueId);
            Assert.AreEqual("This Issue", addedIssue.Name);
            Assert.AreEqual("This Description", addedIssue.Description);

            //Assert - Refreshed collection
            var loadedIssue = Assert.ContainsSingle(viewModel.TechnicalIssues);

            Assert.AreEqual(12, loadedIssue.TechnicalIssueId);
            Assert.AreEqual("This Issue", loadedIssue.Name);
            Assert.AreEqual("This Description", loadedIssue.Description);

            //Assert - Form and status message
            Assert.IsNull(viewModel.SelectedIssue);
            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.AreEqual(string.Empty, viewModel.Description);
            Assert.IsFalse(viewModel.IsEditMode);
            Assert.AreEqual(
                "New technical issue This Issue added.",
                viewModel.StatusMessage);
        }

        [TestMethod]
        public void AddIssueCommand_WhenNameIsEmpty_DisplaysValidationError()
        {
            //Arrange
            var viewModel = CreateViewModel();

            viewModel.Name = string.Empty;
            viewModel.Description = "This Description";

            var exception = Assert.ThrowsExactly<ArgumentException>(() =>
                _technicalIssueService.CreateTechnicalIssue(new TechnicalIssue
                {
                    Name = viewModel.Name,
                    Description = viewModel.Description
                }));

            //Act
            viewModel.AddIssueCommand.Execute(null);

            //Assert
            Assert.IsFalse(_issueRepository.AddCalled);
            Assert.IsEmpty(_issueRepository.Issues);
            Assert.IsEmpty(viewModel.TechnicalIssues);
            Assert.AreEqual(exception.Message, viewModel.StatusMessage);
        }

        //UPDATE_ISSUE_COMMAND
        [TestMethod]
        public void UpdateIssueCommand_WhenSuccessful_UpdatesIssueAndRefreshesList()
        {
            //Arrange
            var issue = CreateIssue();

            _issueRepository.Issues.Add(issue);

            var viewModel = CreateViewModel();

            viewModel.SelectedIssue = issue;
            viewModel.Name = "Updated Issue";
            viewModel.Description = "Updated Description";

            //Act
            viewModel.UpdateIssueCommand.Execute(null);

            //Assert - Repository
            Assert.IsTrue(_issueRepository.UpdateCalled);

            var updatedIssue = Assert.ContainsSingle(_issueRepository.Issues);

            Assert.AreEqual(issue.TechnicalIssueId, updatedIssue.TechnicalIssueId);
            Assert.AreEqual("Updated Issue", updatedIssue.Name);
            Assert.AreEqual("Updated Description", updatedIssue.Description);

            //Assert - Refreshed collection
            var loadedIssue = Assert.ContainsSingle(viewModel.TechnicalIssues);

            Assert.AreEqual(issue.TechnicalIssueId, loadedIssue.TechnicalIssueId);
            Assert.AreEqual("Updated Issue", loadedIssue.Name);
            Assert.AreEqual("Updated Description", loadedIssue.Description);

            //Assert - Form and status message
            Assert.IsNull(viewModel.SelectedIssue);
            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.AreEqual(string.Empty, viewModel.Description);
            Assert.IsFalse(viewModel.IsEditMode);
            Assert.AreEqual(
                "Technical issue Updated Issue updated successfully.",
                viewModel.StatusMessage);
        }

        //DELETE_ISSUE_COMMAND
        [TestMethod]
        public void DeleteIssueCommand_WhenSuccessful_DeletesIssueAndRefreshesList()
        {
            //Arrange
            var issue = CreateIssue();

            _issueRepository.Issues.Add(issue);
            _confirmationService.ConfirmResult = true;

            var viewModel = CreateViewModel();

            viewModel.SelectedIssue = issue;

            //Act
            viewModel.DeleteIssueCommand.Execute(null);

            //Assert - Repository and collection
            Assert.IsTrue(_confirmationService.ConfirmCalled);
            Assert.IsTrue(_issueRepository.DeleteCalled);
            Assert.IsEmpty(_issueRepository.Issues);
            Assert.IsEmpty(viewModel.TechnicalIssues);

            //Assert - Form and status message
            Assert.IsNull(viewModel.SelectedIssue);
            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.AreEqual(string.Empty, viewModel.Description);
            Assert.IsFalse(viewModel.IsEditMode);
            Assert.AreEqual(
                $"Technical issue: {issue.Name} deleted successfully.",
                viewModel.StatusMessage);
        }

        [TestMethod]
        public void DeleteIssueCommand_WhenConfirmationCancelled_DoesNotDeleteIssue()
        {
            //Arrange
            var issue = CreateIssue();

            _issueRepository.Issues.Add(issue);
            _confirmationService.ConfirmResult = false;

            var viewModel = CreateViewModel();

            viewModel.SelectedIssue = issue;

            //Act
            viewModel.DeleteIssueCommand.Execute(null);

            //Assert - Confirmation
            Assert.IsTrue(_confirmationService.ConfirmCalled);

            Assert.AreEqual(
                $"Are you sure you want to delete technical issue: {issue.Name}?",
                _confirmationService.LastMessage);

            Assert.AreEqual(
                "Delete Technical Issue",
                _confirmationService.LastTitle);

            //Assert - Repository and collection
            Assert.IsFalse(_issueRepository.DeleteCalled);
            Assert.ContainsSingle(_issueRepository.Issues);
            Assert.ContainsSingle(viewModel.TechnicalIssues);

            //Assert - Form and status message
            Assert.AreEqual(issue, viewModel.SelectedIssue);
            Assert.IsTrue(viewModel.IsEditMode);
            Assert.AreEqual(
                "Technical issue deletion cancelled.",
                viewModel.StatusMessage);
        }

        [TestMethod]
        public void DeleteIssueCommand_WhenIssueIsAssociatedWithProject_DisplaysError()
        {
            //Arrange
            var issue = CreateIssue();

            var project = new Project
            {
                ProjectId = 1
            };

            project.TechnicalIssues.Add(issue);

            _issueRepository.Issues.Add(issue);
            _projectRepository.Projects.Add(project);
            _confirmationService.ConfirmResult = true;

            var viewModel = CreateViewModel();

            viewModel.SelectedIssue = issue;

            var exception = Assert.ThrowsExactly<InvalidOperationException>(() =>
                _technicalIssueService.DeleteTechnicalIssue(issue.TechnicalIssueId));

            //Act
            viewModel.DeleteIssueCommand.Execute(null);

            //Assert - Repository and collection
            Assert.IsTrue(_confirmationService.ConfirmCalled);
            Assert.IsFalse(_issueRepository.DeleteCalled);
            Assert.ContainsSingle(_issueRepository.Issues);
            Assert.ContainsSingle(viewModel.TechnicalIssues);

            //Assert - Form and status message
            Assert.AreEqual(issue, viewModel.SelectedIssue);
            Assert.IsTrue(viewModel.IsEditMode);
            Assert.AreEqual(exception.Message, viewModel.StatusMessage);
        }

        //REFRESH
        [TestMethod]
        public void Refresh_WhenExecuted_ResetsFormAndReloadsIssues()
        {
            //Arrange
            var originalIssue = CreateIssue(
                id: 1,
                name: "Original Issue",
                description: "Original Description");

            _issueRepository.Issues.Add(originalIssue);

            var viewModel = CreateViewModel();

            viewModel.SelectedIssue = originalIssue;
            viewModel.StatusMessage = "Previous status message";

            var newIssue = CreateIssue(
                id: 2,
                name: "New Issue",
                description: "New Description");

            _issueRepository.Issues.Clear();
            _issueRepository.Issues.Add(newIssue);

            //Act
            viewModel.Refresh();

            //Assert - Refreshed collection
            var loadedIssue = Assert.ContainsSingle(viewModel.TechnicalIssues);

            Assert.AreEqual(newIssue.TechnicalIssueId, loadedIssue.TechnicalIssueId);
            Assert.AreEqual(newIssue.Name, loadedIssue.Name);
            Assert.AreEqual(newIssue.Description, loadedIssue.Description);

            //Assert - Form and status message
            Assert.IsNull(viewModel.SelectedIssue);
            Assert.AreEqual(string.Empty, viewModel.Name);
            Assert.AreEqual(string.Empty, viewModel.Description);
            Assert.AreEqual(string.Empty, viewModel.StatusMessage);
            Assert.IsFalse(viewModel.IsEditMode);
        }
    }
}
