using Catalog.Domain.Abstractions;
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
            throw new ArgumentNullException("o nome é OBRIGATÓRIO", nameof(name));
        }

        ArgumentNullException.ThrowIfNull(price);

         if (price.Amount <= 0)
        {
            throw new ArgumentException("O preço precisa se maior que zero", nameof(price));
        }

        if (categoryId == Guid.Empty) 
        {
            throw new ArgumentException
                ("A categoria é obrigatória!", nameof(categoryId));
        }

      
        Name = name;
        Desription = desription;
        Price = price;
        Categoryid = categoryId;
        IsActive= true;
        
    }

    public void UpdatePrince(Money price)
    {
        ArgumentNullException.ThrowIfNull(price);
        if (price.Amount <= 0)
            throw new ArgumentException("o valor temque ser maior que zero");

        Price = price;
        MarkAsUpdated();
    }

    public void ChangeCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty) 
        {
            throw new ArgumentException("A categoria é obgrigatória!",
                nameof(categoryId));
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
