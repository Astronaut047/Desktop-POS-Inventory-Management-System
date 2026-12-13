using iText.Layout.Borders;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CafePOS_Project.Models
{
    public class Member
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "กรุณากรอกชื่อ")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "กรุณากรอกนามสกุล")]
        public string LastName { get; set; }

        public string Email { get; set; }

        [Required(ErrorMessage = "กรุณากรอกเบอร์โทรศัพท์")]
        public string Phone { get; set; }

        public string ShippingAddress { get; set; }
        public string BillingAddress { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "คะแนนสะสมติดลบไม่ได้")]
        public int RewardPoints { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public virtual ICollection<Order> Orders { get; set; }
    }
}