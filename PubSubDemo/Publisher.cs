using System;
using System.Threading.Tasks;

namespace PubSubDemo;

public class Publisher
{
    private readonly MessageHub _hub;
    private readonly string _id;

    public Publisher(string id, MessageHub hub)
    {
        _id = id;
        _hub = hub;
    }

    public async Task PublishLoopAsync(string topic, int count = 5)
    {
        var random = new Random();
        for (int i = 1; i <= count; i++)
        {
            string msg = $"Message {i} from publisher {_id}";
            Console.WriteLine($"[Publisher {_id}] publishing: {msg}");
            await _hub.PublishAsync(topic, msg);
            await Task.Delay(random.Next(500, 1500));
        }
        Console.WriteLine($"[Publisher {_id}] finished publishing to '{topic}'.");
    }
}