using InfnetEcommerceContext.Cart.API.Services.Payments;

namespace InfnetEcommerceContext.Cart.API.Services
{
    public class CheckoutService
    {
        private readonly IPaymentGateway _paymentGateway;

        public CheckoutService(IPaymentGateway paymentGateway)
        {
            _paymentGateway = paymentGateway;
        }

        public Task<bool> ConfirmCheckoutAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return _paymentGateway.RequestPaymentAsync(userId, cancellationToken);
        }
    }
}
