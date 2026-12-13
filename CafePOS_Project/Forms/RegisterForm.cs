using MaterialSkin.Controls;
using System;
using System.Linq;
using System.Windows.Forms;

namespace CafePOS_Project.Forms
{
    public partial class RegisterForm : MaterialForm
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnSubmitReg_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRegName.Text) || string.IsNullOrWhiteSpace(txtRegPhone.Text))
            {
                MessageBox.Show("กรุณากรอกชื่อและเบอร์โทรศัพท์ให้ครบถ้วน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new Data.AppDbContext())
            {
                // 2. เช็คเบอร์โทรซ้ำ
                if (db.Members.Any(m => m.Phone == txtRegPhone.Text.Trim()))
                {
                    MessageBox.Show("เบอร์โทรศัพท์นี้เป็นสมาชิกอยู่แล้ว!", "ผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 3. แยกชื่อ-นามสกุล
                string[] nameParts = txtRegName.Text.Trim().Split(new char[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
                string fName = nameParts.Length > 0 ? nameParts[0] : "-";
                string lName = nameParts.Length > 1 ? nameParts[1] : "-";

                // 4. บันทึกลง Database
                db.Members.Add(new Models.Member
                {
                    FirstName = fName,
                    LastName = lName,
                    Phone = txtRegPhone.Text.Trim(),
                    Email = txtRegEmail.Text.Trim(),
                    ShippingAddress = "-",
                    BillingAddress = "-",
                    RewardPoints = 0, // สมัครใหม่เริ่มที่ 0 แต้ม
                    IsActive = true
                });
                db.SaveChanges();
            }

            MessageBox.Show("สมัครสมาชิกสำเร็จ! คุณสามารถสะสมแต้มได้ทันที", "ยินดีต้อนรับ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close(); // ปิดหน้าต่างนี้ลง
        }
    }
}