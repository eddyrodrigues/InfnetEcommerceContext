namespace InfnetEcommerceContext.Cart.API.Services.Payments
{
    /// <summary>
    /// Porta que o Cart usa para pedir a criação de um pagamento (DIP no nível de serviço).
    /// O CheckoutService conhece só esta abstração; o transporte (HTTP, fila etc.)
    /// fica em um adaptador registrado na composição (Program.cs).
    /// </summary>
    public interface IPaymentGateway
    {
        /// <returns>true quando o serviço de pagamento aceitou o pedido.</returns>
        Task<bool> RequestPaymentAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
