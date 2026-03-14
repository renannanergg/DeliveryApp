namespace DeliveryApp.Domain.Entities;

public class Product : Entity
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public int RestaurantId { get; private set; }
    public bool IsActive { get; private set; }

    protected Product() { }

    public Product(string name, string description, decimal price, int restaurantId)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        Price = price;
        RestaurantId = restaurantId;
        IsActive = true;
    }

    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice <= 0) throw new ArgumentException("Price must be positive.", nameof(newPrice));
        Price = newPrice;
        SetUpdatedAt();
    }

    public void UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Name is required.", nameof(newName));
        Name = newName;
        SetUpdatedAt();
    }

    public void UpdateDescription(string newDescription)
    {
        Description = newDescription ?? string.Empty;
        SetUpdatedAt();
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
        SetUpdatedAt();
    }
}
