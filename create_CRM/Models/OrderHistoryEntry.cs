namespace create_CRM.Models
{
    public class OrderHistoryEntry
    {
        public DateTime Date { get; set; }
        public string OldStatus { get; set; } = string.Empty;
        public string NewStatus { get; set; } = string.Empty;
    }
}