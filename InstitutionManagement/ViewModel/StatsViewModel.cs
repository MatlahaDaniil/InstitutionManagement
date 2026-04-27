namespace InstitutionManagement.ViewModel
{
    public class StatsViewModel
    {
        public int TotalRequests { get; set; }
        public int Approved { get; set; }
        public int Rejected { get; set; }
        public int UsersCount { get; set; }
        public List<DailyStat> DailyStats { get; set; }
    }
}
