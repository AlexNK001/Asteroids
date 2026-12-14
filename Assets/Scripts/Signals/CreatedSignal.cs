public class CreatedSignal<T> where T : PhysicBody
{
    public CreatedSignal(T body)
    {
        Body = body;
    }

    public T Body { get; }
}
