using Microsoft.AspNetCore.Mvc;
using OutboxPOC.Data;
using OutboxPOC.Models;
using System.Text.Json;

namespace OutboxPOC.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _db;

        public OrdersController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderRequest request)
        {
            var order = new Order
            {
                Id = Guid.NewGuid(),
                ProductName = request.ProductName,
                Price = request.Price
            };

            var orderEvent = new
            {
                order.Id,
                order.ProductName,
                order.Price
            };

            var outbox = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                Type = "OrderCreated",
                Content = JsonSerializer.Serialize(orderEvent),
                OccurredOn = DateTime.UtcNow
            };

            _db.Orders.Add(order);
            _db.OutboxMessages.Add(outbox);

            await _db.SaveChangesAsync();

            return Ok(order);
        }
    }

    public class CreateOrderRequest
    {
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
