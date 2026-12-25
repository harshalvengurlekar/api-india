namespace ApiIndia.Api.Contracts.Common;

/// <summary>
/// A list that is equal to another list when both hold equal items in the same order.
/// Records compare a plain list or array by reference, so use this type for lists inside a record.
/// </summary>
public sealed class ValueList<T> : List<T>, IEquatable<ValueList<T>>
{
    public bool Equals(ValueList<T>? other)
    {
        return other != null && this.SequenceEqual(other);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as ValueList<T>);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var item in this)
        {
            hash.Add(item);
        }

        return hash.ToHashCode();
    }
}
