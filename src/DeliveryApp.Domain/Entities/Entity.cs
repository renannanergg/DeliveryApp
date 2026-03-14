namespace DeliveryApp.Domain.Entities;

public abstract class Entity
{
    public int Id { get; protected set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    protected Entity()
    {
        CreatedAt = DateTime.Now;
    }

    // Método para atualizar a data de modificação automaticamente
    public void SetUpdatedAt() => UpdatedAt = DateTime.Now;
}