using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CafePOS_Project.Models // ชื่อ namespace ตรงนี้จะเป็นชื่อโปรเจกต์น้อง
{
    public class Category
    {
        [Key] // กำหนดให้ Id เป็น Primary Key
        public int Id { get; set; }

        [Required(ErrorMessage = "กรุณากรอกชื่อหมวดหมู่")] // Data Validation ดักค่าว่าง
        [MaxLength(100)]
        public string Name { get; set; }

        public string Description { get; set; }

        // Navigation Property: บอกว่า 1 หมวดหมู่ มีสินค้าได้หลายชิ้น (เผื่อไว้เชื่อมความสัมพันธ์)
        public virtual ICollection<Product> Products { get; set; }
    }
}