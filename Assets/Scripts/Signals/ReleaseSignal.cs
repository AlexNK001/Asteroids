public class ReleaseSignal<T> where T : PhysicBody
{
    public ReleaseSignal(PhysicBody body)
    {
        Body = body;
    }
    
    public PhysicBody Body { get; }
}
