//using Contracts;
//using MassTransit;

//namespace payments_api.Consumers
//{
//    public class OrderPlacedConsumer : IConsumer<OrderPlacedEvent>
//    {
//        private readonly IBus _bus;
//        private readonly Services.IPaymentGateway _gateway;
//        private readonly ILogger<OrderPlacedConsumer> _logger;
//        public OrderPlacedConsumer(IBus bus, Services.IPaymentGateway gateway, ILogger<OrderPlacedConsumer> logger)
//        { _bus = bus; _gateway = gateway; _logger = logger; }

//        public async Task Consume(ConsumeContext<OrderPlacedEvent> context)
//        {
//            var o = context.Message;
//            var approved = await _gateway.ProcessAsync(o.UserId, o.GameId, o.Price, context.CancellationToken);
//            var ev = new PaymentProcessedEvent(o.OrderId, o.UserId, o.GameId, o.Price,
//                approved ? PaymentStatus.Approved : PaymentStatus.Rejected,
//                approved ? null : "Saldo insuficiente",
//                DateTime.UtcNow);
//            await _bus.Publish(ev);
//            _logger.LogInformation("Pagamento {Status} para Order {OrderId}", ev.Status, ev.OrderId);
//        }
//    }
//}
