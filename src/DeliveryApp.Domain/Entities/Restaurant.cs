using DeliveryApp.Domain.ValueObjects;

namespace DeliveryApp.Domain.Entities;

public class Restaurant : Entity
{
    public string BusinessName { get; private set; }
    public string CNPJ { get; private set; }
    public string CuisineType { get; private set; }
    public Address Address { get; private set; }
    public bool IsActive { get; private set; }

    // Relacionamento com User
    public int UserId { get; private set; }
    public virtual User User { get; private set; }

    // Construtor para o EF Core
    protected Restaurant() { }

    public Restaurant(string businessName, string cnpj, string cuisineType, Address address, int userId)
    {
        BusinessName = businessName;
        CNPJ = cnpj;
        CuisineType = cuisineType;
        Address = address;
        UserId = userId;
        IsActive = true;
    }

    public void UpdateInfo(string name, string cuisine, Address address)
    {
        BusinessName = name;
        CuisineType = cuisine;
        Address = address;
        SetUpdatedAt(); // Método da classe Entity
    }

    public void Deactivate() => IsActive = false;

    // Associa um usuário a este restaurante (útil para cadastros atomizados)
    public void AttachUser(User user)
    {
        User = user ?? throw new ArgumentNullException(nameof(user));
        UserId = user.Id;
        SetUpdatedAt();
    }
}