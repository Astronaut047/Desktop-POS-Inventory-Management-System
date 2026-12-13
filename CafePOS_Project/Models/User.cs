using iText.Layout.Borders;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CafePOS_Project.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "กรุณากรอก Username")]
        public string Username { get; set; }

        [Required(ErrorMessage = "กรุณากรอก Password")]
        public string PasswordHash { get; set; }

        [Required(ErrorMessage = "กรุณากรอก ชื่อ-นามสกุล")]
        public string FullName { get; set; }

        [Required]
        public string Role { get; set; } // เช่น "Admin" หรือ "Staff"

        public bool IsActive { get; set; } = true;

        public virtual ICollection<Order> Orders { get; set; }
    }
}