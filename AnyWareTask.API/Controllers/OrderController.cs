using AnyWareTask.API.Dtos;
using AnyWareTask.API.Helpers;
using AnyWareTask.Application.Interfaces;
using AnyWareTask.Domain.Entities;
using AnyWareTask.Infrastructure.RedisCacheService;
using Microsoft.AspNetCore.Mvc;

namespace AnyWareTask.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OrderController> _logger;
        private readonly IOrdercache _ordercache;

        public OrderController(IUnitOfWork unitOfWork,ILogger<OrderController> logger,IOrdercache ordercache)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _ordercache = ordercache;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiCustomResponse<IReadOnlyList<Order>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiCustomResponse<IReadOnlyList<Order>>>> GetAllOrders()
        {
            var orders = await _unitOfWork.Repository<Order>().GetAllAsync();
            return Ok(ApiCustomResponse<IReadOnlyList<Order>>.SuccessResponse(orders));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiCustomResponse<Order>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCustomResponse<Order>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiCustomResponse<Order>>> CreateOrder([FromBody] CreateOrderDto orderDto)
        {
            var order = new Order
            {
                CustomerName = orderDto.CustomerName,
                Product = orderDto.Product,
                Amount = orderDto.Amount
            };
            _unitOfWork.Repository<Order>().AddEntity(order);
            await _unitOfWork.CompleteAsync();
            await _ordercache.SetOrderAsyncToCache(order);
            return Ok(ApiCustomResponse<Order>.SuccessResponse(order));
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiCustomResponse<Order>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCustomResponse<Order>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiCustomResponse<Order>>> GetOrderById(int id)
        {
            var orderCached = await _ordercache.GetOrderAsyncFromCache(id);
            if (orderCached != null)
            {
                _logger.LogInformation("Order with ID {OrderId} retrieved from cache.", id);
                return Ok(ApiCustomResponse<Order>.SuccessResponse(orderCached));
            }
            var order = await _unitOfWork.Repository<Order>().GetById(id);
            if (order == null)
            {
                _logger.LogWarning("Order with ID {OrderId} not found.", id);
                return NotFound(ApiCustomResponse<Order>.FailResponse("Order not found"));
            }
            return Ok(ApiCustomResponse<Order>.SuccessResponse(order));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiCustomResponse<Order>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiCustomResponse<Order>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiCustomResponse<Order>>> DeleteById(int id)
        {
            var order = await _unitOfWork.Repository<Order>().GetById(id);
            if (order == null)
            {
                _logger.LogWarning("Order with ID {OrderId} not found for deletion.", id);
                return NotFound(ApiCustomResponse<Order>.FailResponse("Order not found"));
            }
            _unitOfWork.Repository<Order>().DeleteEntity(order);
            await _unitOfWork.CompleteAsync();

            var IsDeletedFromCache = await _ordercache.DeleteOrderAsyncFromCache(id);
            if (!IsDeletedFromCache)
                  _logger.LogWarning("Order with ID {OrderId} could not be deleted from cache.", id);

            return Ok(ApiCustomResponse<Order>.SuccessResponse(order, "Data Deleted successfully"));
        }




    }

}

