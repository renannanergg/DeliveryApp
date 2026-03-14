using DeliveryApp.Domain.Enums;

namespace DeliveryApp.Domain.Entities;

public class Deliverer : Entity
{
    public string VehiclePlate { get; private set; }
    public VehicleType Vehicle { get; private set; }
    public bool IsAvailable { get; private set; }

    // Relacionamento com User
    public int UserId { get; private set; }
    public virtual User User { get; private set; }

    protected Deliverer() { }

    public Deliverer(VehicleType vehicle, string vehiclePlate, int userId)
    {
        Vehicle = vehicle;
        VehiclePlate = vehiclePlate;
        UserId = userId;
        IsAvailable = false;
    }

    public void ToggleAvailability()
    {
        IsAvailable = !IsAvailable;
        SetUpdatedAt();
    }

    public void UpdateVehicleInfo(VehicleType? vehicle, string? vehiclePlate)
    {
        var changed = false;

        if (vehicle.HasValue && vehicle.Value != Vehicle)
        {
            Vehicle = vehicle.Value;
            changed = true;
        }

        if (!string.IsNullOrWhiteSpace(vehiclePlate) && vehiclePlate != VehiclePlate)
        {
            VehiclePlate = vehiclePlate!;
            changed = true;
        }

        if (changed) SetUpdatedAt();
    }

    // Associa um usuário a este entregador (útil para cadastros atomizados)
    public void AttachUser(User user)
    {
        User = user ?? throw new ArgumentNullException(nameof(user));
        UserId = user.Id;
        SetUpdatedAt();
    }
}