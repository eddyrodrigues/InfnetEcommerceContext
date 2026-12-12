using InfnetEcommerceContext.Cart.API.Models.DTOs;
using InfnetEcommerceContext.Cart.API.Models.Entities;
using InfnetEcommerceContext.Cart.API.Repository.Repositories;
using InfnetEcommerceContext.Cart.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace InfnetEcommerceContext.Cart.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartWriter cartWriter;
        private readonly CartService cartService;
        private readonly CheckoutService checkoutService;

        public CartController(ICartWriter cartWriter, CartService cartService, CheckoutService checkoutService)
        {
            this.cartWriter = cartWriter;
            this.cartService = cartService;
            this.checkoutService = checkoutService;
        }
        // GET: api/<CartController>
        [HttpGet]
        [Authorize]
        public async Task<ActionResult> Get()
        {

            // get userId from token 

            var userId = HttpContext.User.Claims.Where(c => c.Type == "id").FirstOrDefault()?.Value;

            if (userId == null)
            {
                return ValidationProblem("userId");
            }

            var gUserId = new Guid(userId);

            return Ok(await cartService.GetCreateUserCart(gUserId));
        }

        // GET api/<CartController>/5
        //[HttpGet]
        //[Authorize]
        //public async Task<CartEntityResponse> GetAsync(Guid id)
        //{
        //    return await cartService.GetById(id);
        //}

        // POST api/<CartController>
        [HttpPost]
        public IActionResult Post([FromBody] NewCartRequest value)
        {
            if (value == null)
            {
                return BadRequest(ModelState);
            }

            if (value.ProductsId == null ||  value.ProductsId.Count == 0)
            {
                return BadRequest(ModelState);
            }

            var cartEntity = new CartEntity();
            cartEntity.UserId = value.UserId;

            cartWriter.Add(cartEntity);
            return Ok(cartEntity);
        }

        // PUT api/<CartController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<CartController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }

        // GET api/<CartController>/5
        [HttpGet("user-id/{id}")]
        public async Task<CartEntityResponse> GetByUserIdAsync(Guid id)
        {
            return await cartService.GetCartByUserId(id);
        }

        [HttpDelete("user-id/{id}/product/{productId}")]
        public async Task<CartEntityResponse> DeleteCartProductAsync(Guid id, Guid productId)
        {
            return await cartService.DeleteCartProduct(id, productId);
        }

        [HttpPut("product/{productId}")]
        [Authorize]
        public async Task<ActionResult<CartEntityResponse>> AddCartProductAsync(Guid productId)
        {
            // get userId from token 

            var userId = HttpContext.User.Claims.Where(c => c.Type == "id").FirstOrDefault()?.Value;

            if (userId == null)
            {
                return ValidationProblem("userId");
            }

            var gUserId = new Guid(userId);
            return await cartService.AddCartProduct(gUserId, productId);
        }

        [HttpPost("confirm-checkout")]
        public async Task<IActionResult> ConfirmCheckout(Guid userId, CancellationToken cancellationToken)
        {
            var accepted = await checkoutService.ConfirmCheckoutAsync(userId, cancellationToken);

            if (!accepted)
            {
                return Problem(statusCode: StatusCodes.Status502BadGateway,
                    title: "O serviço de pagamento não aceitou o checkout.");
            }

            return Ok();
        }
    }
}
