using System;
using System.Threading.Tasks;

namespace Common.MessageBus
{
    public interface IMessageBus
    {
        void Publish<T>(T message, string queueName) where T : class;
        void Subscribe<T>(string queueName, Action<T> handler) where T : class;
        Task PublishAsync<T>(T message, string queueName) where T : class;
    }
}