using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Google.Cloud.PubSub.V1;
using Google.Protobuf;

namespace ConsoleLearn
{
    public class gcpmsgsuscriber
    {
        static async Task Main()
        {
            string ProjectId = "mylearning-467515";
            string subscriptionId = "mydemo-subscription";
            SubscriptionName subscriptionName = SubscriptionName.FromProjectSubscription(ProjectId, subscriptionId);
            SubscriberClient sc = await SubscriberClient.CreateAsync(subscriptionName);
            await sc.StartAsync((PubsubMessage msg, CancellationToken ct) =>
            {
                string text = msg.Data.ToStringUtf8();
                if(string.IsNullOrEmpty(text))
                {
                    Console.WriteLine("No message received.");
                    return Task.FromResult(SubscriberClient.Reply.Nack);
                }
                else
                {
                    Console.WriteLine($"Received message {msg.MessageId}: {text}");
                    foreach (var attr in msg.Attributes)
                    {
                        Console.WriteLine($"{attr.Key}:{attr.Value}");
                    }
                    return Task.FromResult(SubscriberClient.Reply.Ack);
                }
                    
            });
            Console.ReadLine();


        }
    }
}
