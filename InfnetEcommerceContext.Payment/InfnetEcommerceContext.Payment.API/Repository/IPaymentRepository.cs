using InfnetEcommerceContext.Payment.API.Models;

namespace InfnetEcommerceContext.Payment.API.Repository
{
    /// <summary>
    /// Porta de persistência usada pelo PaymentService (DIP).
    /// O serviço depende desta abstração, e não da classe concreta com EF Core.
    /// </summary>
    public interface IPaymentRepository
    {
        List<PaymentEntity> GetByUserId(Guid userId);

        PaymentEntity Add(PaymentEntity entity);
    }
}
