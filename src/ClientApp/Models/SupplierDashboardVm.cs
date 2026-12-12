namespace ClientApp.Models
{
    public class SupplierDashboardVm
    {
        public int TotalProducts { get; set; }

        public int TotalFarmerRequests { get; set; }

        public int TotalQuotations { get; set; }

        public int TotalDeliveries { get; set; }

        public int PendingRequests { get; set; }

        public int AcceptedRequests { get; set; }

        public int RejectedRequests { get; set; }

        public List<SupplierFarmerRequestVm> RecentRequests { get; set; } = new();
    }
}
