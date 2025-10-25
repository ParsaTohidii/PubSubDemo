# Sub–Pub Demo

### 🎯 Goal

Implement the **Publish–Subscribe** pattern to demonstrate a conceptual understanding of the event flow between Publishers and Subscribers.

---

## 🧱 Architecture

```
Publisher --> MessageHub (Broker) --> Subscriber(s)
```

* **MessageHub**: Holds topics and subscribers’ callbacks
* **Publisher**: Publishes messages to a topic
* **Subscriber**: Registers callbacks to receive messages

---

## 🚀 How to Run

```bash
# 1. Create a new project (optional if you already have the source)
dotnet new console -n PubSubDemo
cd PubSubDemo

# 2. Replace files with the provided source
# 3. Run
dotnet run
```

Sample output:

```
=== Publish–Subscribe Pattern Demo (.NET) ===

[Subscriber Alice] subscribed to 'news.sports'.
[Subscriber Bob] subscribed to 'news.sports'.
[Subscriber Charlie] subscribed to 'news.weather'.
[Publisher SportsPub] publishing: Message 1 from publisher SportsPub
--> [Subscriber Alice] got message on 'news.sports': Message 1 from publisher SportsPub
--> [Subscriber Bob] got message on 'news.sports': Message 1 from publisher SportsPub
...
=== Demo finished ===
```

---

## 🧩 Design Notes

* Thread-safe using `ConcurrentDictionary` and locks
* Non-blocking: messages are sent with `Task.Run`
* Maintainable and extensible for multiple Topics and Publishers
