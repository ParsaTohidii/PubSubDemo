using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PubSubDemo;

/// <summary>
/// Core Broker that manages topic subscriptions and message dispatching.
/// </summary>
public class MessageHub
{
    private readonly ConcurrentDictionary<string, List<Func<string, Task>>> _subscribers = new();

    /// <summary>
    /// Subscribe a callback to a topic.
    /// </summary>
    public void Subscribe(string topic, Func<string, Task> callback)
    {
        var list = _subscribers.GetOrAdd(topic, _ => new List<Func<string, Task>>());
        lock (list)
        {
            list.Add(callback);
        }
    }

    /// <summary>
    /// Unsubscribe a callback from a topic.
    /// </summary>
    public void Unsubscribe(string topic, Func<string, Task> callback)
    {
        if (_subscribers.TryGetValue(topic, out var list))
        {
            lock (list)
            {
                list.Remove(callback);
            }
        }
    }

    /// <summary>
    /// Publish a message to all subscribers of the topic.
    /// </summary>
    public async Task PublishAsync(string topic, string message)
    {
        if (!_subscribers.TryGetValue(topic, out var list)) return;

        List<Func<string, Task>> subscribersCopy;
        lock (list)
        {
            subscribersCopy = new List<Func<string, Task>>(list);
        }

        foreach (var subscriber in subscribersCopy)
        {
            // Dispatch asynchronously
            _ = Task.Run(() => subscriber(message));
        }
    }
}