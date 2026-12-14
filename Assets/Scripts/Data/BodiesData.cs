using System.Collections.Generic;

public sealed class BodiesData
{
    private readonly List<PhysicBody> _bodies = new();

    public PhysicBody this[int index] => _bodies[index];
    public int Count => _bodies.Count;
    
    public void Add(PhysicBody body)
    {
        _bodies.Add(body);
    }

    public void Remove(PhysicBody body)
    {
        _bodies.Remove(body);
    }
}
