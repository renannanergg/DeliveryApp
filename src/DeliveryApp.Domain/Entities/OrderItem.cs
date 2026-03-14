using DeliveryApp.Domain.Core;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace DeliveryApp.Domain.Entities;

public class OrderItem : ValueObject
{
    [BsonElement("productId")]
    public int ProductId { get; }

    [BsonElement("productName")]
    public string ProductName { get; }

    [BsonElement("quantity")]
    public int Quantity { get; }

    [BsonElement("price")]
    public decimal Price { get; }

    public OrderItem(int productId, string productName, int quantity, decimal price)
    {
        if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
        ProductId = productId;
        ProductName = productName ?? throw new ArgumentNullException(nameof(productName));
        Quantity = quantity;
        Price = price;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return ProductId;
        yield return ProductName;
        yield return Quantity;
        yield return Price;
    }
}
