using Eurodan.Core.Models;
using Eurodan.Core.Services;
using Eurodan.Tests.Fakes;
using Eurodan.WPF.ViewModels;

namespace Eurodan.Tests.ViewModelTests;

[TestClass]
public class ProjectOverviewViewModelTests
{
    private const int ExitTravelDistancesId = 1;
    private const int SmokeControlId = 2;
    private ProjectOverviewViewModel _viewModel = null!;

    [TestInitialize]
    public void Setup()
    {
        var projectRepository = new FakeProjectRepository();
        var clientRepository = new FakeClientRepository();
        var buildingRepository = new FakeBuildingRepository();
        var buildingClassRepository = new FakeBuildingClassRepository();
        var issueRepository = new FakeTechnicalIssueRepository();

        var client = new Client
        {
            ClientId = 1,
            CompanyName = "Test Client",
        };
        var building = new Building
        {
            BuildingId = 1,
            Name = "Test Building",
            Address = "Test Address",
        };
        var exitTravelDistances = new TechnicalIssue
        {
            TechnicalIssueId = ExitTravelDistancesId,
            Name = "Exit Travel Distances",
        };
        var smokeControl = new TechnicalIssue
        {
            TechnicalIssueId = SmokeControlId,
            Name = "Smoke Control",
        };

        clientRepository.Clients.Add(client);
        buildingRepository.Buildings.Add(building);
        issueRepository.Issues.Add(exitTravelDistances);
        issueRepository.Issues.Add(smokeControl);

        projectRepository.Projects.AddRange(new[]
        {
            new Project
            {
                ProjectId = 1,
                ProjectNumber = "FE-2026-031",
                ProjectName = "Exit and smoke review",
                ClientId = client.ClientId,
                Buildings = new() { building },
                TechnicalIssues = new() { exitTravelDistances, smokeControl }
            },
            new Project
            {
                ProjectId = 2,
                ProjectNumber = "FE-2026-032",
                ProjectName = "Exit review",
                ClientId = client.ClientId,
                Buildings = new() { building },
                TechnicalIssues = new() { exitTravelDistances }
            },
            new Project
            {
                ProjectId = 3,
                ProjectNumber = "FE-2025-031",
                ProjectName = "Smoke review",
                ClientId = client.ClientId,
                Buildings = new() { building },
                TechnicalIssues = new() { smokeControl }
            }
        });


        var projectService = new ProjectService(
            projectRepository,
            clientRepository,
            buildingRepository,
            buildingClassRepository,
            issueRepository);

        _viewModel = new ProjectOverviewViewModel(projectService);
        Assert.IsTrue(_viewModel.LoadProjects());
    }


    [TestMethod]
    public void Projects_WhenTwoTechnicalIssuesAreSelected_ShowsOnlyProjectsWithBoth()
    {
        // Arrange
        var exitTravelDistances = _viewModel.TechnicalIssueOptions.Single(
            option => option.TechnicalIssue.TechnicalIssueId == ExitTravelDistancesId);
        var smokeControl = _viewModel.TechnicalIssueOptions.Single(
            option => option.TechnicalIssue.TechnicalIssueId == SmokeControlId);

        // Act
        exitTravelDistances.IsSelected = true;
        smokeControl.IsSelected = true;

        // Assert
        var row = Assert.ContainsSingle(_viewModel.Projects);
        Assert.AreEqual("FE-2026-031", row.Project.ProjectNumber);
    }

    [TestMethod]
    public void Projects_WhenNumberAndTechnicalIssueAreSet_ShowsOnlyProjectsMatchingBoth()
    {
        // Arrange
        var exitTravelDistances = _viewModel.TechnicalIssueOptions.Single(
            option => option.TechnicalIssue.TechnicalIssueId == ExitTravelDistancesId);

        // Act 
        exitTravelDistances.IsSelected = true;
        _viewModel.ProjectSearchText = "031";

        // Assert
        var row = Assert.ContainsSingle(_viewModel.Projects);
        Assert.AreEqual("FE-2026-031", row.Project.ProjectNumber);
    }

    [TestMethod]
    public void ProjectSearchText_WhenNoProjectsMatch_ShowsNoProjectsAndMessage()
    {
        // Act
        _viewModel.ProjectSearchText = "verification";
        // Assert
        Assert.IsEmpty(_viewModel.Projects);
        Assert.AreEqual("No projects match your search", _viewModel.StatusMessage);
    }
}
