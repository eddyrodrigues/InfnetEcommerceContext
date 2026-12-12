using System.Net.Http.Json;

namespace InfnetEcommerceContext.Cart.API.Services.Payments
{
    /// <summary>
    /// Adaptador HTTP para o Payment.API. É o único ponto do Cart que conhece
    /// o endereço e o formato da chamada. O HttpClient vem do IHttpClientFactory
    /// (typed client), configurado em Program.cs.
    /// </summary>
    public sealed class HttpPaymentGateway : IPaymentGateway
    {
        private readonly HttpClient _client;
        private readonly ILogger<HttpPaymentGateway> _logger;

        public HttpPaymentGateway(HttpClient client, ILogger<HttpPaymentGateway> logger)
        {
            _client = client;
            _logger = logger;
        }

        public async Task<bool> RequestPaymentAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                // Mesmo corpo que o CheckoutService enviava antes: { "UserId": ... }
                var response = await _client.PostAsJsonAsync("/Payment", new { UserId = userId }, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Payment.API respondeu {StatusCode} ao criar o pagamento do usuário {UserId}",
                        (int)response.StatusCode, userId);
                }

                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Falha ao chamar o Payment.API para o usuário {UserId}", userId);
                return false;
            }
        }
    }
}
