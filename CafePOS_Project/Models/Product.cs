using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafePOS_Project.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "กรุณากรอกชื่อสินค้า")]
        public string Name { get; set; }

        public string Description { get; set; }
        public string UsageInstruction { get; set; }
        public string ImagePath { get; set; }

        public DateTime? MfgDate { get; set; }
        public DateTime? ExpDate { get; set; }

        // ดักจับไม่ให้ราคาและสต๊อกติดลบ (Validation)
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "ราคาต้นทุนห้ามติดลบ")]
        public decimal CostPrice { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "ราคาขายห้ามติดลบ")]
        public decimal SalePrice { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "จำนวนสต๊อกห้ามติดลบ")]
        public int StockQuantity { get; set; }

        public string Status { get; set; } = "Ready";

        // สร้างความสัมพันธ์ (Foreign Key) ไปยังหมวดหมู่
        [Required(ErrorMessage = "กรุณาเลือกหมวดหมู่")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}