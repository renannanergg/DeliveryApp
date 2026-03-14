using DeliveryApp.Domain.ValueObjects;

namespace DeliveryApp.Domain.Entities;

public class User : Entity
{
    public string Name { get; private set; } 
    public Email Email { get; private set; }
    public string PhoneNumber { get; private set; }
    public Address Address { get; private set; }
    public string PasswordHash { get; private set; } 

    public User() { }

    public User(string name, Email email, string phoneNumber, Address address, string passwordHash)
    {
        Name = name;
        Email = email;
        PhoneNumber = phoneNumber;
        Address = address;
        PasswordHash = passwordHash;
    }
    public void UpdatePhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber)) throw new ArgumentException("Telefone inválido.");
        PhoneNumber = phoneNumber;
    }

    public void UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Nome inválido.");
        Name = newName;
    }

    public void UpdateAddress(Address newAddress)
    {
        Address = newAddress ?? throw new ArgumentException("Endereço não pode ser nulo.");
    }

    public void ChangePassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
    }
    
}