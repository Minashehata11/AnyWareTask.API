using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AnyWareTask.Domain.Entities
{
    public class Order:BaseEntity
    {
        [Required]
        public string CustomerName { get; set; }

        [Required]
        public string Product { get; set; }
        [Required]
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
