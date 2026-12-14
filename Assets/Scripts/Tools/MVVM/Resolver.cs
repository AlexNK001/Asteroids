using System.Linq;
using Zenject;

public class Resolver
{
    [Inject]
    public Resolver(CustomScanner scanner, ViewModelContainer viewModelContainer, ViewContainer viewContainer)
    {
        var a = viewModelContainer.Get();
        var b = viewContainer.Get();
        object[] scanning = a.Concat(b).ToArray();
        scanner.Contact(scanning);
    }
}