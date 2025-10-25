using System;
using System.Threading.Tasks;

namespace PubSubDemo;

public class Subscriber
{
    private readonly string _id;
    private readonly MessageHub _hub;

    public Subscriber(string id, MessageHub hub)
    {
        _id = id;
        _hub = hub;
    }

    public void SubscribeTo(string topic)
    {
        _hub.Subscribe(topic, async (msg) =>
        {
            Console.WriteLine($"--> [Subscriber {_id}] got message on '{topic}': {msg}");
            await Task.Delay(200); // simulate processing
        });
        Console.WriteLine($"[Subscriber {_id}] subscribed to '{topic}'.");
    }
}