using Catalog.Domain.Abstractions;

namespace Catalog.Domain.Entities;

public class Category : Entity
{
   
    public string Name { get; private set; }
    public string Description { get; private set; }
    public bool IsActive { get; private set; }
    
    public Category(string name, string description)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentException("O nome da categoria é Obrigatório");
    
        
        Name = name;
        Description = description;
        IsActive = true;
        CreatedAt = DateTime.Now;

    }

    public void Update(string name, string description)
    {
        
        if (string.IsNullOrWhiteSpace(name))

        Name = name;
        Description= description;
        MarkAsUpdated();
    
    }

    public void Activate()
    {
        IsActive = true;
       MarkAsUpdated() ;
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }


}
