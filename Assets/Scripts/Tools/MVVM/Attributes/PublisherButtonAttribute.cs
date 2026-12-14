using System;

[AttributeUsage(AttributeTargets.Field)]
public class PublisherButtonAttribute : BaseAttribute
{
    public PublisherButtonAttribute(string key) : base(key) { }
}

[AttributeUsage(AttributeTargets.Method)]
public class SubscriberButtonAttribute : BaseAttribute
{
    public SubscriberButtonAttribute(string key) : base(key) { }
}