namespace PayFlowAPI.Models
{
    public class FastPayRequest
    {
        public decimal TransactionAmount { get; set; }
        public string? Currency { get; set; }
        public Payer? Payer { get; set; }
        public int? Installments { get; set; }
        public string? Description { get; set; }
    }

    public class Payer
    {
        public string? Email { get; set; }
    }
}
