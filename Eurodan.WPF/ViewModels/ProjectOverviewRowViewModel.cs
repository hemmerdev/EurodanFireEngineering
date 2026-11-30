using Eurodan.Core.Models;
using Eurodan.WPF.ViewModels.enums;

// Represents a single row in the Project Overview view
namespace Eurodan.WPF.ViewModels
{
    public class ProjectOverviewRowViewModel(Project project, string clientCompanyName)
    {
        public Project Project { get; } = project ??
                throw new ArgumentNullException(nameof(project));
        public string ClientCompanyName { get; } = clientCompanyName ??
                throw new ArgumentNullException(nameof(clientCompanyName));
        public string BuildingNames =>
            string.Join(", ", Project.Buildings.Select(building => building.Name));
        public string BuildingClassCodes =>
            string.Join(", ", Project.BuildingClasses.Select(bc => bc.ClassCode));
        public string TechnicalIssueNames =>
            string.Join(", ", Project.TechnicalIssues.Select(ti => ti.Name));
        public PaymentStatusFilter PaymentStatus
        {
            get
            {
                if (Project.OutstandingAmount is null ||
                    Project.InvoicedAmount is null)
                {
                    return PaymentStatusFilter.NotSpecified;
                }
                if (Project.IsPaid)
                {
                    return PaymentStatusFilter.Paid;
                }

                return PaymentStatusFilter.NotPaid;
            }
        }
    }
}
