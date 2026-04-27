using InstitutionManagement.Models;

namespace InstitutionManagement.ViewModel
{
    public class RequestsViewModel
    {
        public List<InstitutionRequest> Requests { get; set; }

        public int PendingCount { get; set; }
        public int ApprovedCount { get; set; }
        public int RejectedCount { get; set; }

        public string CurrentFilter { get; set; }
    }
}
