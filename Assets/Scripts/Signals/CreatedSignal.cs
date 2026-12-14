public class CreatedSignal<T> where T : PhysicBody
{
    public CreatedSignal(PhysicBody body)
    {
        Body = body;
    }

    public PhysicBody Body { get; }
}
