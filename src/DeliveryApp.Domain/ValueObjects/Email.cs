using DeliveryApp.Domain.Core;
using System.Text.RegularExpressions;


namespace DeliveryApp.Domain.ValueObjects
{
    public class Email : ValueObject
    {
        public string Address { get; }

        public Email(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("O e-mail não pode ser vazio.");

            // Regex simples para validação
            if (!Regex.IsMatch(address, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("Formato de e-mail inválido.");

            Address = address.ToLower().Trim();
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Address;
        }
     
        public override string ToString() => Address;
    }
}
