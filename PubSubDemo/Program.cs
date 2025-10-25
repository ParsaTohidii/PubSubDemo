using System;
using System.Threading.Tasks;

namespace PubSubDemo;

internal class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Publish–Subscribe Pattern Demo (.NET) ===\n");

        var hub = new MessageHub();

        var sportsSub1 = new Subscriber("Alice", hub);
        var sportsSub2 = new Subscriber("Bob", hub);
        var weatherSub = new Subscriber("Charlie", hub);

        sportsSub1.SubscribeTo("news.sports");
        sportsSub2.SubscribeTo("news.sports");
        weatherSub.SubscribeTo("news.weather");

        var pubSports = new Publisher("SportsPub", hub);
        var pubWeather = new Publisher("WeatherPub", hub);

        var t1 = pubSports.PublishLoopAsync("news.sports", 5);
        var t2 = pubWeather.PublishLoopAsync("news.weather", 3);

        await Task.WhenAll(t1, t2);

        Console.WriteLine("\n=== Demo finished ===");
    }
}