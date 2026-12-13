using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafePOS_Project.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Range(0, double.MaxValue)]
        public decimal Subtotal { get; set; }

        [Range(0, int.MaxValue)]
        public int DiscountPoints { get; set; }

        [Range(0, double.MaxValue)]
        public decimal DiscountAmount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal GrandTotal { get; set; }

        public string PaymentMethod { get; set; }

        // ใครเป็นคนขายบิลนี้ (ต้องมีเสมอ)
        [Required]
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // ลูกค้าสมาชิก (เป็น Null ได้ถ้าเป็นลูกค้าทั่วไป)
        public int? MemberId { get; set; }
        [ForeignKey("MemberId")]
        public virtual Member Member { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}