namespace Outbox.Worker.Model;

public class OrderEventDto
{
    public long OrderId { get; set; }
    public long CustomerId { get; set; }
    public string OrderDate { get; set; }
    public double GrandTotal { get; set; }
    public List<OrderItemDetailDto> Items { get; set; } = new List<OrderItemDetailDto>();
    public ShippingAddressInfoDto ShippingAddress { get; set; }
}

public class OrderItemDetailDto
{
    public long ProductId { get; set; }
    public int Quantity { get; set; }
    public double UnitPrice { get; set; }
}

public class ShippingAddressInfoDto
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string AddressLine1 { get; set; }
    public string AddressLine2 { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string PostalCode { get; set; }
    public string Country { get; set; }
}
