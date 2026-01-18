using Confluent.Kafka;
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Kafka Basic Example");
        Console.WriteLine("===================");

        var bootstrapServers = "localhost:9092";
        var topic = "test-topic";

        Console.WriteLine("\n1. Starting Producer...");
        await RunProducerAsync(bootstrapServers, topic);

        Console.WriteLine("\n2. Starting Consumer (press Ctrl+C to exit)...");
        await RunConsumerAsync(bootstrapServers, topic);
    }

    static async Task RunProducerAsync(string bootstrapServers, string topic)
    {
        var config = new ProducerConfig
        {
            BootstrapServers = bootstrapServers,
            ClientId = "kafka-basic-producer"
        };

        using var producer = new ProducerBuilder<Null, string>(config).Build();

        for (int i = 1; i <= 5; i++)
        {
            var message = $"Message {i} at {DateTime.Now}";
            var kafkaMessage = new Message<Null, string> { Value = message };

            await producer.ProduceAsync(topic, kafkaMessage);
            Console.WriteLine($"[Producer] Sent: {message}");
            await Task.Delay(1000);
        }

        producer.Flush(TimeSpan.FromSeconds(10));
    }

    static async Task RunConsumerAsync(string bootstrapServers, string topic)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = bootstrapServers,
            GroupId = "kafka-basic-consumer",
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        using var consumer = new ConsumerBuilder<Null, string>(config).Build();
        consumer.Subscribe(topic);

        try
        {
            Console.WriteLine("[Consumer] Listening for messages...");
            while (true)
            {
                var consumeResult = consumer.Consume();
                Console.WriteLine($"[Consumer] Received: {consumeResult.Message.Value}");
            }
        }
        catch (OperationCanceledException)
        {
            consumer.Close();
        }
    }
}
