

using Catalog.Domain.ValueObjects;

namespace Catalog.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name {  get; private set; }
    public string Desription { get; private set; }
    public Money Price { get; private set; }
    public Guid Categoryid { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }


    public Product(string name,
                    string desription,
                    Money price,
                    Guid categoryId)
    {
        if (string.IsNullOrEmpty(name))
        { 
            throw new ArgumentNullException("o nome é OBRIGATÓRIO", nameof(name));
        }
         if (price.Amount <= 0)
        {
            throw new ArgumentException("O preçp precisa se maior que zero", nameof(price));
        }

        if (categoryId == Guid.Empty) 
        {
            throw new ArgumentException
                ("A categoria mé pbrogatória!", nameof(categoryId));
        }

        Id = Guid.NewGuid();
        Name = name;
        Desription = desription;
        Price = price;
        Categoryid = categoryId;
        IsActive= true;
        CreatedAt = DateTime.UtcNow;

    }

    public void UpdatePrince(decimal price)
    {
        if (price <= 0)
            throw new ArgumentException("o valor temque ser maior que zero");

    }

    public void ChangeCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
            throw new ArgumentException("A categoria bé obgrigatória!");
    }
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    
    public void Desactivate()
    {  
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    
    }



}
