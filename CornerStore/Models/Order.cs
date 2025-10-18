
namespace CornerStore.Models;

public class Order
{
  public int Id { get; set; }
  public int CashierId { get; set; } 
  public DateTime? PaidOnDate { get; set; }
  public List<OrderProduct> OrderProducts { get; set; } = new();
  public Cashier Cashier { get; set; } = null!;
  public decimal Total => OrderProducts?.Sum(op => op.Quantity * (op.Product?.Price ?? 0M)) ?? 0M;
}
