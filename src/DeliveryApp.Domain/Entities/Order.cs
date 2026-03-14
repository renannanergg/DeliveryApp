using DeliveryApp.Domain.Enums;
using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.ValueObjects;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Linq;


namespace DeliveryApp.Domain.Entities
{
    public class Order
    {
        [BsonId] // ID do documento no MongoDB 
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; private set; }

        [BsonElement("customerId")]
        public int CustomerId { get; private set; }

        [BsonElement("customerName")]
        public string CustomerName { get; private set; }

        [BsonElement("restaurant")]
        public Restaurant Restaurant { get; private set; }

        [BsonElement("delivererId")]
        public int? DelivererId { get; private set; } 

        [BsonElement("delivererName")]
        public string? DelivererName { get; private set; }

        [BsonElement("items")]
        public List<OrderItem> Items { get; private set; }

        [BsonElement("deliveryAddress")]
        public Address DeliveryAddress { get; private set; }

        [BsonElement("totalValue")]
        public decimal TotalValue { get; private set; }

        [BsonElement("status")]
        public OrderStatus Status { get; private set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; private set; }

        // Parameterless ctor required by MongoDB deserializer
        protected Order() { }

        public Order(int customerId, string customerName, Restaurant restaurant, List<OrderItem> items, Address deliveryAddress)
        {
            Id = Guid.NewGuid();
            CustomerId = customerId;
            CustomerName = customerName;
            Restaurant = restaurant ?? throw new ArgumentNullException(nameof(restaurant));
            Items = items ?? throw new ArgumentNullException(nameof(items));
            DeliveryAddress = deliveryAddress ?? throw new ArgumentNullException(nameof(deliveryAddress));
            Status = OrderStatus.Pending;
            CreatedAt = DateTime.UtcNow;

            CalculateTotal();
        }

        private void CalculateTotal()
        {
            TotalValue = Items.Sum(i => i.Price * i.Quantity);
        }

        public void AssignDeliverer(int delivererId, string delivererName)
        {
            // Apenas pode aceitar se o pedido estiver pronto para coleta
            if (Status != OrderStatus.ReadyForPickup)
                throw new DomainException("Pedido não está disponível para aceite.");

            DelivererId = delivererId;
            DelivererName = delivererName;
        }

        public void Confirm()
        {
            if (Status != OrderStatus.Pending)
                throw new DomainException("Somente pedidos pendentes podem ser confirmados.");

            Status = OrderStatus.Confirmed;
        }

        public void MarkAsReadyForPickup()
        {
            if (Status != OrderStatus.Confirmed)
                throw new DomainException("Somente pedidos confirmados podem ser marcados como prontos para coleta.");

            Status = OrderStatus.ReadyForPickup;
        }

        public void StartDelivery()
        {
            if (Status != OrderStatus.ReadyForPickup)
                throw new DomainException("Somente pedidos prontos para coleta podem ser marcados como em trânsito.");

            Status = OrderStatus.InTransit;
        }

        public void CompleteDelivery()
        {
            if (Status != OrderStatus.InTransit)
                throw new DomainException("Somente pedidos em trânsito podem ser marcados como entregues.");

            Status = OrderStatus.Delivered;
        }

        public void Cancel()
        {
            if (Status == OrderStatus.Delivered || Status == OrderStatus.Cancelled)
                throw new DomainException("Pedidos entregues ou já cancelados não podem ser cancelados.");

            Status = OrderStatus.Cancelled;
        }
    }
}
