
namespace Catalog.Domain.Abstractions;

public abstract class Entity : IEquatable<Entity>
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

    public bool Equals(Entity? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        { 
            return true; 
        }

        if (GetType() != other.GetType())
        {
            return false;        
        }

        return Id == other.Id;

    }

    public override bool Equals(object? obj)
    {
        return obj is Entity entity && Equals(entity);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(GetType(), Id);
    }

    public static bool operator ==(Entity? left, Entity? right)
    {

        if (left is null)
        {
            return right is null;
        }

        return left.Equals(right);

    }

    public static bool operator !=(Entity? left, Entity? right)
    {
        return !(left == right);
    }

}