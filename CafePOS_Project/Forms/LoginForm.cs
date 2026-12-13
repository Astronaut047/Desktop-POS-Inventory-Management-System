using CafePOS_Project.Forms;
using MaterialSkin;          // เพิ่มบรรทัดนี้ด้วยสำหรับการตั้งค่าสี
using MaterialSkin.Controls; // 1. เพิ่มบรรทัดนี้เข้ามา
using System;
using System.Windows.Forms;

namespace CafePOS_Project
{
    public partial class LoginForm : MaterialForm
    {
        public LoginForm()
        {
            InitializeComponent();
            // เริ่มต้นใช้งาน MaterialSkinManager
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);

            // ตั้งค่าเป็นโหมดสว่าง (เปลี่ยนเป็น DARK ได้ถ้าชอบโหมดมืด)
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;

            // กำหนดโทนสี (สีหลัก, สีตอนชี้เมาส์, สีพื้น, สีเน้น, สีตัวอักษร)
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Brown800, Primary.Brown900,
                Primary.Brown500, Accent.DeepOrange200,
                TextShade.WHITE
                );
            SeedUsersData();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. ดัก Validation ก่อนส่งไป Database (กัน Error)
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("กรุณากรอก Username และ Password ให้ครบถ้วน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. ใช้ Entity Framework ตรวจสอบข้อมูลในฐานข้อมูล
            using (var db = new Data.AppDbContext())
            {
                // ค้นหา User ที่ตรงกับที่พิมพ์มา (สมมติว่า Password ยังไม่ได้เข้ารหัสแบบซับซ้อนเพื่อความง่ายในการทดสอบก่อน)
                var user = db.Users.FirstOrDefault(u => u.Username == txtUsername.Text && u.PasswordHash == txtPassword.Text);

                if (user != null)
                {
                    // ตรวจสอบ Requirement 7.2: เช็คว่าโดนล็อคบัญชีอยู่หรือไม่
                    if (!user.IsActive)
                    {
                        MessageBox.Show("บัญชีนี้ถูกระงับการใช้งาน กรุณาติดต่อผู้ดูแลระบบ", "ผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // ถ้ารหัสถูกและบัญชีใช้งานได้
                    MessageBox.Show($"ยินดีต้อนรับคุณ {user.FullName} ({user.Role})", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 1. สร้างหน้าต่าง MainForm ขึ้นมา
                    MainForm mainForm = new MainForm(user.Id, user.FullName, user.Role);

                    // 2. สั่งให้ MainForm แสดงขึ้นมา
                    mainForm.Show();

                    // 3. ซ่อนหน้า Login นี้ไปซะ
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("ชื่อผู้ใช้งานหรือรหัสผ่านไม่ถูกต้อง!", "ผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SeedUsersData()
        {
            using (var db = new Data.AppDbContext())
            {
                if (!db.Users.Any())
                {
                    db.Users.Add(new Models.User { Username = "admin", PasswordHash = "1234", FullName = "ผู้ดูแลระบบ (Admin)", Role = "Admin", IsActive = true });
                    db.Users.Add(new Models.User { Username = "manager", PasswordHash = "1111", FullName = "ผู้จัดการร้าน", Role = "Manager", IsActive = true });
                    db.Users.Add(new Models.User { Username = "cashier", PasswordHash = "1111", FullName = "พนักงานแคชเชียร์", Role = "Cashier", IsActive = true });

                    // เปลี่ยนจาก Barista เป็นพนักงานจัดเตรียมสินค้า/สต๊อก (ใช้ Role "Staff" แทนได้)
                    db.Users.Add(new Models.User { Username = "staff", PasswordHash = "1111", FullName = "พนักงานจัดสต๊อกสินค้า", Role = "Staff", IsActive = true });

                    db.SaveChanges();
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (var regForm = new Forms.RegisterForm())
            {
                regForm.ShowDialog();
            }
        }
    }
}
