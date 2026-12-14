using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UniRx;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed class CustomScanner
{
    private readonly List<IDisposable> _handlers = new();

    private readonly BindingFlags _bindingAttribute =
        BindingFlags.Public |
        BindingFlags.NonPublic |
        BindingFlags.DeclaredOnly |
        BindingFlags.Instance;

    private readonly Dictionary<string, PublisherInfo> _publishers = new();
    private readonly Dictionary<string, SubscribersInfo> _subscribers = new();
    private readonly Dictionary<string, PublisherInfo> _publishersCollection = new();
    private readonly Dictionary<string, SubscribersInfo> _subscribersCollection = new();
    private readonly Dictionary<string, PublisherInfo> _publisherButtons = new(); //
    private readonly Dictionary<string, SubscribersInfo> _subscriberButtons = new(); //

    public void Contact(object[] objects)
    {
        foreach (var item in objects)
        {
            Collect(item);
        }

        Connect();
        // ConnectCollection();

        // Debug.Log("step 2 publisherButtons:");
        // foreach (var item in _publisherButtons)
        // {
        //     Debug.Log($"{item.Key} {item.Value}");
        // }
        //
        // Debug.Log("step 2 subscriberButtons:");
        // foreach (var item in _subscriberButtons)
        // {
        //     Debug.Log($"{item.Key} {item.Value.Count()}");
        // }

        ConnectButton();
    }

    private void Collect(object instance)
    {
        MemberInfo[] members = instance.GetType().GetMembers(_bindingAttribute);

        foreach (MemberInfo member in members)
        {
            var attribute = member.GetCustomAttribute<BaseAttribute>();

            switch (attribute)
            {
                case PublisherAttribute publisherAttribute when member is FieldInfo fieldInfo:
                    _publishers.Add(publisherAttribute.Key, new(instance, fieldInfo));
                    break;

                case SubscriberAttribute subscriberAttribute when member is MethodInfo methodInfo:
                    if (_subscribers.ContainsKey(subscriberAttribute.Key) == false)
                        _subscribers.Add(subscriberAttribute.Key, new SubscribersInfo());

                    _subscribers[subscriberAttribute.Key].Add(new SubscriberInfo(instance, methodInfo));
                    break;

                case PublisherCollectionAttribute collectionAttribute when member is FieldInfo fieldInfo:
                    _publishersCollection.Add(collectionAttribute.Key, new(instance, fieldInfo));
                    break;

                case SubscriberCollectionAttribute collectionAttribute when member is MethodInfo methodInfo:
                    if (_subscribersCollection.ContainsKey(collectionAttribute.Key) == false)
                        _subscribersCollection.Add(collectionAttribute.Key, new SubscribersInfo());

                    _subscribersCollection[collectionAttribute.Key].Add(instance, methodInfo);
                    break;

                case PublisherButtonAttribute subscriberAttribute when member is FieldInfo fieldInfo:
                    _publisherButtons.Add(subscriberAttribute.Key, new(instance, fieldInfo));
                    // Debug.Log($"step 1 add to publisher dictionary {subscriberAttribute.Key}");//
                    break;

                case SubscriberButtonAttribute subscriberAttribute when member is MethodInfo methodInfo:
                    if (_subscriberButtons.ContainsKey(subscriberAttribute.Key) == false)
                        _subscriberButtons.Add(subscriberAttribute.Key, new SubscribersInfo());

                    _subscriberButtons[subscriberAttribute.Key].Add(new SubscriberInfo(instance, methodInfo));
                    // Debug.Log($"step 1 add to subscriber dictionary {subscriberAttribute.Key}");//
                    break;
            }
        }
    }

    private void Connect()
    {
        foreach (var publisher in _publishers)
        {
            object reactiveField = publisher.Value.GetInstance();
            Type genericTypeParam = reactiveField.GetType().GetGenericArguments()[0];

            Type delegateType = typeof(Action<>).MakeGenericType(genericTypeParam);
            Type observerType = typeof(ActionObserver<>).MakeGenericType(genericTypeParam);
            Type observableType = typeof(IObservable<>).MakeGenericType(genericTypeParam);

            Type[] types = { typeof(IObserver<>).MakeGenericType(genericTypeParam) };
            MethodInfo subscribeMethod = observableType.GetMethod("Subscribe", types);

            foreach (var subscriber in _subscribers[publisher.Key])
            {
                var handler = Delegate.CreateDelegate(delegateType, subscriber.Instance, subscriber.Method);
                object observer = Activator.CreateInstance(observerType, handler);
                IDisposable subscription = (IDisposable)subscribeMethod.Invoke(reactiveField, new[] { observer });
                _handlers.Add(subscription);
                // Debug.Log($"CS key: {publisher.Key} P: {publisher.Value.Field.Name} S: {subscriber.Method.Name}");
            }
        }
    }

    private void ConnectCollection()
    {
        foreach (var publisher in _publishersCollection)
        {
            string key = publisher.Key;

            object reactiveCollection = publisher.Value.GetInstance();
            Type elementType = reactiveCollection.GetType().GetGenericArguments()[0];

            MethodInfo observeAddMethod = reactiveCollection.GetType().GetMethod("ObserveAdd");

            Type observableType = typeof(IObservable<>)
                .MakeGenericType(typeof(CollectionAddEvent<>)
                    .MakeGenericType(elementType));

            Type funcType = typeof(Func<>).MakeGenericType(observableType);
            Delegate observeAddDelegate = Delegate.CreateDelegate(funcType, reactiveCollection, observeAddMethod);

            object observable = observeAddDelegate.DynamicInvoke();

            foreach (var subscriber in _subscribersCollection[key])
            {
                Type eventType = typeof(CollectionAddEvent<>).MakeGenericType(elementType);
                Type actionType = typeof(Action<>).MakeGenericType(eventType);

                Delegate handler = Delegate.CreateDelegate(actionType, subscriber.Instance, subscriber.Method);

                MethodInfo subscribeMethod = typeof(ObservableExtensions)
                    .GetMethods()
                    .First(m => m.Name == "Subscribe" && m.GetParameters().Length == 2)
                    .MakeGenericMethod(eventType);

                IDisposable subscription = (IDisposable)subscribeMethod.Invoke(null, new[] { observable, handler });
                _handlers.Add(subscription);
            }
        }
    }

    private void ConnectButton()
    {
        foreach (var publisher in _publisherButtons)
        {
            object instance = publisher.Value.GetInstance();

            if (instance is Button button)
            {
                // Debug.Log($" step 3 this is button {button}");
                // button.onClick.AddListener(() => Debug.Log($"im button"));

                foreach (var subscriber in _subscriberButtons[publisher.Key])
                {
                    UnityAction handler = (UnityAction)Delegate.CreateDelegate(
                        typeof(UnityAction),
                        subscriber.Instance,
                        subscriber.Method);

                    button.onClick.AddListener(handler);
                    _handlers.Add(new ButtonSubscription(button, handler));
                }
            }
        }
    }
}

public sealed class ButtonSubscription : IDisposable
{
    private readonly Button _button;
    private readonly UnityAction _handler;

    public ButtonSubscription(Button button, UnityAction handler)
    {
        _button = button;
        _handler = handler;
    }

    public void Dispose()
    {
        if (_button != null)
            _button.onClick.RemoveListener(_handler);
    }
}