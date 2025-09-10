using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Cloud.PubSub.V1;

namespace ConsoleLearn
{
    public class gcloudpubsubreciver
    {
        static async Task Main()
        {
            string ProjectId = "mylearning-467515";
            string topicID = "mydemotopic";
            TopicName topicName = TopicName.FromProjectTopic(ProjectId, topicID);
            PublisherClient pc = await PublisherClient.CreateAsync(topicName);
            string message = "Hello my name is ajai verma";
            PubsubMessage msg= new PubsubMessage
            {
                Data = Google.Protobuf.ByteString.CopyFromUtf8(message)
            };
            string msgId = await pc.PublishAsync(msg);
            Console.WriteLine($"Published message with ID: {msgId}");
        }
    }
}
