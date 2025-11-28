using System.ComponentModel.DataAnnotations;

namespace AnyWareTask.API.Dtos
{
    public class CreateOrderDto
    {
        [Required]
        public string CustomerName { get; set; }

        [Required]
        public string Product { get; set; }
        [Required]
        public decimal Amount { get; set; }
    }
}
