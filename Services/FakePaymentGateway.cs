//namespace payments_api.Services
//{
//    public class FakePaymentGateway : IPaymentGateway
//    {
//        private readonly ILogger<FakePaymentGateway> _logger;
//        public FakePaymentGateway(ILogger<FakePaymentGateway> logger) { _logger = logger; }

//        public Task<bool> ProcessAsync(string userId, string gameId, decimal price, CancellationToken ct = default)
//        {
//            // Aprova pagamentos até 100.00, rejeita acima (simulação)
//            var approved = price <= 100m;
//            _logger.LogInformation("Gateway: pagamento {Status} para User {UserId}, Game {GameId}, Price {Price}",
//                approved ? "Aprovado" : "Rejeitado", userId, gameId, price);
//            return Task.FromResult(approved);
//        }
//    }
//}
