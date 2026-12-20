using System;
using System.Linq;
namespace Catalog.Domain.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency = "BRL")
    {
        if (amount < 0)
        {
            throw new  ArgumentException("O valor não pode ser Negativo", nameof(amount));
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("A moeda é obrigatória", nameof(currency));
        }

            currency = currency.Trim().ToUpperInvariant();

       if (currency.Length != 3 ||!currency.All(c => c >= 'A' && c <= 'Z'))
         {
            throw new ArgumentException(
                    "A moeda deve possuir três letras", nameof(currency));
         }
            Amount = amount;
            Currency = currency;
            
         
    }
}
