using Catalog.Domain.Abstractions;
using Catalog.Domain.Exceptions;
using Catalog.Domain.ValueObjects;




namespace Catalog.Domain.Entities;

public class Product : Entity
{
   
    public string Name {  get; private set; }
    public string Desription { get; private set; }
    public Money Price { get; private set; }
    public Guid Categoryid { get; private set; }
    public bool IsActive { get; private set; }
   

    public Product(string name,
                    string desription,
                    Money price,
                    Guid categoryId)
    {
        if (string.IsNullOrEmpty(name))
        { 
            throw new DomainException("o nome é OBRIGATÓRIO");
        }

        ArgumentNullException.ThrowIfNull(price);

         if (price.Amount <= 0)
        {
            throw new DomainException("O preço precisa se maior que zero");
        }

        if (categoryId == Guid.Empty) 
        {
            throw new DomainException
                ("A categoria é obrigatória!");
        }

      
        Name = name;
        Desription = desription;
        Price = price;
        Categoryid = categoryId;
        IsActive= true;
        
    }

    public void UpdatePrice(Money price)
    {
        ArgumentNullException.ThrowIfNull(price);
        if (price.Amount <= 0)
            throw new DomainException("o valor tem que ser maior que zero");

        Price = price;
        MarkAsUpdated();
    }

    public void ChangeCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty) 
        {
            throw new DomainException("A categoria é obgrigatória.");
        }

        Categoryid = categoryId;
        MarkAsUpdated();
    }
    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }

    
    public void Deactivate()
    {  
        IsActive = false;
        MarkAsUpdated();

    }



}
