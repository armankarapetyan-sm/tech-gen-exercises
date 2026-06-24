using EntityRuleEngine.Core;

namespace EntityRuleEngine.Entities;

public class OrderEntity : IEntity
{
    public int Id { get; set; }
    public string EntityType => "Order";
    public string CustomerName { get; set; }
    public decimal Amount { get; set; }
    public string CountryCode { get; set; }
    public int ItemCount { get; set; }

    public OrderEntity(int id, string customerName, decimal amount, string countryCode, int itemCount)
    {
        Id = id;
        CustomerName = customerName;
        Amount = amount;
        CountryCode = countryCode;
        ItemCount = itemCount;
    }
}
