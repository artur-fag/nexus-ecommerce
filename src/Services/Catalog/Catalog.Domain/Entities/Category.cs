

namespace Catalog.Domain.Entities;

public class Category
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdateAt { get; private set; }


    public Category(string name, string description)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentException("O nome da categoria é Obrigatório");
    
        Id = Guid.NewGuid();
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
        UpdateAt = DateTime.Now;
    
    }

    public void Activate()
    {
        IsActive = true;
        UpdateAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdateAt = DateTime.UtcNow;
    }


}
