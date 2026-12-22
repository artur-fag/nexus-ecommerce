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
       ValidateName(name);
       ValidatePrice(price);
       ValidateCategory(categoryId);


      
        Name = name;
        Desription = desription;
        Price = price;
        Categoryid = categoryId;
        IsActive= true;
        
    }

    public void UpdatePrice(Money price)
    {
        ValidatePrice(Price);
        
        Price = price;
        MarkAsUpdated();
    }

    public void ChangeCategory(Guid categoryId)
    {
        ValidateCategory(categoryId);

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

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("O nome é obr5igatório");
        }
    }

    private static void ValidateCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
        {

            throw new DomainException("A categoria é obrigatório"); 
        }
    }

    private static void ValidatePrice(Money price)
    {
        if (price.Amount <= 0)
        {
            throw new DomainException("O pr4eço deve ser maior que zero");
        }
    }


}
