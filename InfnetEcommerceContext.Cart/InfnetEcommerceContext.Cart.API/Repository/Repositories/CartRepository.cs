using InfnetEcommerceContext.Cart.API.Models.Entities;
using InfnetEcommerceContext.Cart.API.Repository.DataContext;
using Microsoft.EntityFrameworkCore;

namespace InfnetEcommerceContext.Cart.API.Repository.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly CartContext context;

        public CartRepository(CartContext context)
        {
            this.context = context;
        }

        public List<CartEntity> GetAll()
        {
            return context.Carts.Include(c => c.Products).ToList();
        }

        public void Add(CartEntity cart)
        {
            context.Carts.Add(cart);
            context.SaveChanges();
        }
        public void Update(CartEntity cart)
        {
            context.Carts.Update(cart);
            context.SaveChanges();
        }
        public void Delete(CartEntity cart)
        {
            context.Carts.Remove(cart);
            context.SaveChanges();
        }

        public CartEntity GetByUserId(Guid userId)
        {
            return context.Carts.Where(c => c.UserId == userId).Include(c => c.Products).FirstOrDefault();
        }

        public CartEntity GetById(Guid cartId)
        {
            return context.Carts.Where(c => c.Id == cartId).FirstOrDefault();
        }

        public async Task CommitAsync()
        {
            await context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Papel de leitura do carrinho (ISP). Clientes que só consultam dependem só disto.
    /// </summary>
    public interface ICartReader
    {
        List<CartEntity> GetAll();
        CartEntity GetById(Guid cartId);
        CartEntity GetByUserId(Guid userId);
    }

    /// <summary>
    /// Papel de escrita do carrinho (ISP). O CartController, por exemplo, só cria carrinhos.
    /// </summary>
    public interface ICartWriter
    {
        void Add(CartEntity cart);
        void Update(CartEntity cart);
        void Delete(CartEntity cart);
        Task CommitAsync();
    }

    /// <summary>
    /// Mantida por compatibilidade para quem usa os dois papéis (como o CartService).
    /// </summary>
    public interface ICartRepository : ICartReader, ICartWriter
    {
    }
}
