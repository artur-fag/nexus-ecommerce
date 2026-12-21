
namespace Catalog.Domain.Abstractions;

public abstract class Entity
{
    public Guid Id { get; private set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdateAt { get; set; }

    protected Entity() 
    {
    
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;

    }

    protected void MarkAsUpdated()
    {
        UpdateAt = DateTime.UtcNow;
    }
}
