public class ReleaseSignal<T> where T : PhysicBody
{
    public ReleaseSignal(T body)
    {
        Body = body;
    }
    
    public T Body { get; }
}
