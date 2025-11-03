namespace PayFlowAPI.Models
{
    public class PayFlowRequest
    {
        public decimal Amount { get; set; }
        public string? Currency { get; set; }
    }

}
