namespace InternetCafe.Api.Models;

public class Payment
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public PaymentMethod Method { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsDebtPayment { get; set; }
    public DateTime PaidAt { get; set; }
    public List<PaymentAllocation> Allocations { get; set; } = new();
}
