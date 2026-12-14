using UnityEngine;
using UnityEngine.Pool;
using Zenject;

public sealed class Pool<T> where T : PhysicBody
{
    private readonly T _prefab;
    private readonly DiContainer _container;
    private readonly ObjectPool<T> _bodyPool;

    public Pool(T prefab, DiContainer container)
    {
        _prefab = prefab;
        _container = container;
        _bodyPool = new ObjectPool<T>(OnCreate, OnGet, OnRelease, OnDestroy);
    }

    public T Get()
    {
        var objectPool = _bodyPool.Get();
        return objectPool;
    }

    public void Release(T physic)
    {
        _bodyPool.Release(physic);
    }

    private void OnDestroy(T physic)
    {
        Object.Destroy(physic.gameObject);
    }

    private void OnRelease(T physic)
    {
        physic.gameObject.SetActive(false);
    }

    private void OnGet(T physic)
    {
        physic.gameObject.SetActive(true);
    }

    private T OnCreate()
    {
        var physic = Object.Instantiate(_prefab);
        _container.InjectGameObject(physic.gameObject);
        return physic;
    }
}