using Catalog.Domain.Exceptions;

namespace Catalog.Domain.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency = "BRL")
    {
        if (amount < 0)
        {
            throw new  DomainException("O valor não pode ser Negativo");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new DomainException("A moeda é obrigatória");
        }

            currency = currency.Trim().ToUpperInvariant();

       if (currency.Length != 3 ||!currency.All(c => c >= 'A' && c <= 'Z'))
         {
            throw new DomainException(
                    "A moeda deve possuir três letras");
         }
            Amount = amount;
            Currency = currency;
            
         
    }
}
