namespace IntroEF.Domain;

public class Order(Guid id, string article, DateTimeOffset orderDate, decimal totalPrice)
{
  public Order(string article, DateTimeOffset orderDate, decimal totalPrice) :
    this(Guid.NewGuid(), article, orderDate, totalPrice)
  {
  }
    private Customer? customer;

    public required Customer Customer
    {
        get => customer ?? throw new InvalidOperationException("Customer reference must not be null");
        set
        {
            customer = value ?? throw new ArgumentNullException(nameof(value), "Customer reference must not be null");
            customer.Orders.Add(this);
        }
    }

  public Guid Id { get; set; } = id;

  public string Article { get; set; } = article;

  public DateTimeOffset OrderDate { get; set; } = orderDate;

  public decimal TotalPrice { get; set; } = totalPrice;

  public override string ToString() => $"Order {{ Id: {Id}, Article: {Article}, OrderDate: {OrderDate:d}, TotalPrice: {TotalPrice:F2} }}";
}
