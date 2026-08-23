using System.Threading.Tasks;
using Domain.Events;
using MassTransit;

namespace Application.Consumers
{
    public class PatentCreatedConsumer : IConsumer<PatentCreatedEvent>
    {
        private readonly ILogger<PatentCreatedConsumer> logger;

        public PatentCreatedConsumer(ILogger<PatentCreatedConsumer> logger)
        {
            this.logger = logger;
        }

        public Task Consume(ConsumeContext<PatentCreatedEvent> context)
        {
            var message = context.Message;

            logger.LogInformation(
                "PatentCreatedEvent alindi: Id={PatentId}, PatentNumber={PatentNumber}, Title={Title}",
                message.Id, message.PatentNumber, message.Title);

            // TODO: Elasticsearch indeksleme burada yapilacak.
            return Task.CompletedTask;
        }
    }
}
