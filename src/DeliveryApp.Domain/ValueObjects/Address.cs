using DeliveryApp.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryApp.Domain.ValueObjects
{
    public class Address : ValueObject
    {
        public string Street { get; }
        public string Number { get; }
        public string Neighborhood { get; }
        public string City { get; }
        public string ZipCode { get; }

        public Address(string street, string number, string neighborhood, string city, string zipCode)
        {
            // Validações básicas 
            if (string.IsNullOrWhiteSpace(street)) throw new ArgumentException("Rua é obrigatória.");
            if (string.IsNullOrWhiteSpace(city)) throw new ArgumentException("Cidade é obrigatória.");
            if (string.IsNullOrWhiteSpace(zipCode)) throw new ArgumentException("CEP é obrigatório.");

            Street = street;
            Number = number;
            Neighborhood = neighborhood;
            City = city;
            ZipCode = zipCode;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            // Um endereço só é igual ao outro se TODOS esses campos baterem
            yield return Street;
            yield return Number;
            yield return Neighborhood;
            yield return City;
            yield return ZipCode;
        }

    }




}
