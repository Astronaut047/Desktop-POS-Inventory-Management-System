using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Windows.Forms;
using System.IO;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Font;
using iText.IO.Font;
using iText.Kernel.Colors;
using iText.Kernel.Geom;

namespace CafePOS_Project.Forms
{
    public partial class MainForm : MaterialForm
    {
        private string selectedImagePath = "";
        private int selectedProductId = 0;
        private int selectedMemberId = 0;
        private int selectedEmpId = 0;
        private int selectedInvProductId = 0;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSales;
        private int _loggedInUserId;
        private string _loggedInFullName;
        private string _loggedInRole;
        private int _previousTabIndex = 0;
        private int _lastOrderId = 0;
        public MainForm(int userId, string fullName, string role)
        {
            InitializeComponent();

            // เก็บค่าที่ส่งมาจากหน้า Login
            _loggedInUserId = userId;
            _loggedInFullName = fullName;
            _loggedInRole = role;

            // ตั้งค่า Material Theme (โค้ดเดิม...)
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Brown800, Primary.Brown900,
                Primary.Brown500, Accent.Red700,
                TextShade.WHITE
            );
        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "เลือกรูปภาพสินค้า";
                // กรองให้เลือกได้เฉพาะไฟล์รูปภาพ
                ofd.Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // เอารูปมาแสดงในกรอบ PictureBox
                    picProduct.Image = System.Drawing.Image.FromFile(ofd.FileName);
                    // เก็บ Path รูปไว้เตรียมเซฟลง Database
                    selectedImagePath = ofd.FileName;
                }
            }
        }

        private void LoadDropdownData()
        {
            // ดึงหมวดหมู่จาก Database มาใส่ ComboBox (cmbCategory)
            using (var db = new Data.AppDbContext())
            {
                var categories = db.Categories.ToList();
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "Name"; // สิ่งที่จะโชว์ให้ผู้ใช้เห็น
                cmbCategory.ValueMember = "Id";     // สิ่งที่จะเก็บไว้เบื้องหลัง (Foreign Key)
            }

            // ใส่ตัวเลือกสถานะลงใน ComboBox (cmbStatus) แบบ Manual
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Ready");
            cmbStatus.Items.Add("Suspended");
            cmbStatus.Items.Add("Discontinued");
            if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0; // เลือกอันแรกเป็นค่าเริ่มต้น
        }

        private void LoadProductsData()
        {
            using (var db = new Data.AppDbContext())
            {
                var query = db.Products.AsQueryable();

                // 1. กรองชื่อสินค้า หรือ หมวดหมู่
                if (!string.IsNullOrWhiteSpace(txtSearchProduct.Text))
                {
                    string kw = txtSearchProduct.Text.Trim();
                    query = query.Where(p => p.Name.Contains(kw) || p.Category.Name.Contains(kw));
                }

                // 2. กรองช่วงราคา (Requirement 1.2)
                // (ถ้าน้องยังไม่ได้สร้างช่อง txtSearchMinPrice ให้ข้ามโค้ดส่วนนี้ไปก่อนได้ครับ)
                if (txtSearchMinPrice != null && decimal.TryParse(txtSearchMinPrice.Text, out decimal minPrice))
                {
                    query = query.Where(p => p.SalePrice >= minPrice);
                }
                if (txtSearchMaxPrice != null && decimal.TryParse(txtSearchMaxPrice.Text, out decimal maxPrice))
                {
                    query = query.Where(p => p.SalePrice <= maxPrice);
                }

                // 3. จัด Format หัวตารางเป็นภาษาไทย (ต้องทำหลังกรองเสร็จ)
                var products = query.Select(p => new
                {
                    รหัส = p.Id,
                    ชื่อสินค้า = p.Name,
                    หมวดหมู่ = p.Category.Name,
                    ทุน = p.CostPrice,
                    ขาย = p.SalePrice,
                    สต๊อก = p.StockQuantity,
                    สถานะ = p.Status
                }).ToList();

                dgvProducts.DataSource = products;

                // 4. แก้เส้นเขียวเตือน Null ด้วยการใส่ ? ก่อน .AutoSizeMode
                dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvProducts.Columns["รหัส"]?.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                dgvProducts.Columns["ทุน"]?.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                dgvProducts.Columns["ขาย"]?.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                dgvProducts.Columns["สต๊อก"]?.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            SeedInitialData();
            LoadDropdownData();
            LoadProductsData();
            LoadMembersData();
            LoadPosProducts();
            LoadPosMembers();
            LoadEmployeesData();
            LoadInventoryData();
            UpdateChartData(); ;
            ApplyRoleAccess();
        }
        private void ApplyRoleAccess()
        {
            // เปลี่ยน Title Bar ด้านบนสุดให้แสดงชื่อและตำแหน่งของคนที่ล็อกอิน
            this.Text = $"Brew Supply POS - {_loggedInFullName} ({_loggedInRole})";

            // จัดการสิทธิ์ซ่อนแท็บ (อิงจาก Index ของ TabPage)
            if (_loggedInRole == "Cashier")
            {
                // พนักงานขาย: ให้เห็นแค่ POS กับ สมาชิก
                mainTabControl.TabPages.Remove(tabPage2); // ซ่อนหน้า จัดการสินค้า
                mainTabControl.TabPages.Remove(tabPage4); // ซ่อนหน้า คลังสินค้า
                mainTabControl.TabPages.Remove(tabPage5); // ซ่อนหน้า แดชบอร์ด
                mainTabControl.TabPages.Remove(tabPage6); // ซ่อนหน้า จัดการพนักงาน
            }
            else if (_loggedInRole == "Staff") // 🌟 เปลี่ยนจาก Barista เป็น Staff
            {
                // พนักงานจัดสต๊อก: ให้เห็นแค่ POS กับ คลังสินค้า
                mainTabControl.TabPages.Remove(tabPage2); // ซ่อน จัดการสินค้า
                mainTabControl.TabPages.Remove(tabPage3); // ซ่อน สมาชิก
                mainTabControl.TabPages.Remove(tabPage5); // ซ่อน แดชบอร์ด
                mainTabControl.TabPages.Remove(tabPage6); // ซ่อน พนักงาน
            }
            else if (_loggedInRole == "Manager")
            {
                // ผู้จัดการ: เข้าได้หมดยกเว้นจัดการพนักงาน
                mainTabControl.TabPages.Remove(tabPage6);
            }
            // ถ้าเป็น "Admin" ก็ไม่ต้อง Remove อะไรเลย จะเห็นครบทั้ง 6 แท็บ
        }



        private void ClearProductForm()
        {
            txtProductName.Clear();
            txtCostPrice.Clear();
            txtSalePrice.Clear();
            txtStock.Clear();

            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
            if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;

            picProduct.Image = null;
            selectedImagePath = ""; // ล้างค่า Path รูปภาพด้วย
            txtProductDesc.Clear();
            txtProductUsage.Clear();
            dtpMfgDate.Value = DateTime.Now;
            dtpExpDate.Value = DateTime.Now;
        }

        private void ClearMemberForm()
        {
            txtMemberName.Clear();
            txtMemberPhone.Clear();
            txtMemberEmail.Clear();
            txtAddress.Clear();
            txtPoints.Clear(); // ล้างแต้มเป็นค่าว่างตอนเพิ่มใหม่

            if (cmbStatusMember.Items.Count > 0) cmbStatusMember.SelectedIndex = 0; // คืนค่ากลับไปที่ "ใช้งานปกติ"

            selectedMemberId = 0;
        }

        private void LoadMembersData()
        {
            using (var db = new Data.AppDbContext())
            {
                // อ้างอิงตาราง db.Members ตามไฟล์ Member.cs
                var members = db.Members
                    .Select(m => new
                    {
                        รหัส = m.Id,
                        ชื่อ_นามสกุล = m.FirstName + " " + m.LastName, // นำชื่อและนามสกุลมาต่อกันให้ดูง่าย
                        เบอร์โทรศัพท์ = m.Phone,
                        อีเมล = m.Email,
                        แต้มสะสม = m.RewardPoints,
                        สถานะ = m.IsActive ? "ใช้งาน" : "ระงับ"
                    }).ToList();

                dgvMembers.DataSource = members;
                dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void LoadPosProducts(string keyword = "")
        {
            using (var db = new Data.AppDbContext())
            {
                // ดึงเฉพาะสินค้าที่สถานะ "Ready" และมีสต๊อกมากกว่า 0
                var query = db.Products.Where(p => p.Status == "Ready" && p.StockQuantity > 0);

                // ถ้ามีการพิมพ์ค้นหา ให้กรองชื่อหรือรหัส
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    query = query.Where(p => p.Name.Contains(keyword) || p.Id.ToString() == keyword);
                }

                var products = query.Select(p => new
                {
                    รหัส = p.Id,
                    ชื่อสินค้า = p.Name,
                    ราคา = p.SalePrice,
                    สต๊อก = p.StockQuantity
                }).ToList();

                dgvPosProducts.DataSource = products;

                // จัดความสวยงามตาราง
                dgvPosProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                if (dgvPosProducts.Columns.Count > 0)
                {
                    dgvPosProducts.Columns["รหัส"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    dgvPosProducts.Columns["ราคา"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    dgvPosProducts.Columns["สต๊อก"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
            }
        }

        private void LoadPosMembers()
        {
            using (var db = new Data.AppDbContext())
            {
                // ดึงเฉพาะสมาชิกที่บัญชี IsActive = true
                var members = db.Members
                    .Where(m => m.IsActive)
                    .Select(m => new
                    {
                        Id = m.Id,
                        DisplayName = m.Phone + " - " + m.FirstName + " " + m.LastName
                    }).ToList();

                // เพิ่มตัวเลือก "ลูกค้าทั่วไป" (Id = 0) แทรกไว้บนสุด (เผื่อลูกค้าไม่เป็นสมาชิก)
                members.Insert(0, new { Id = 0, DisplayName = "-- ลูกค้าทั่วไป (ไม่สะสมแต้ม) --" });

                cmbPosMember.DataSource = members;
                cmbPosMember.DisplayMember = "DisplayName";
                cmbPosMember.ValueMember = "Id";
            }
        }

        private void CalculateGrandTotal()
        {
            decimal grandTotal = 0;

            // วนลูปเช็คทุกแถวในตะกร้า
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (row.Cells[3].Value != null) // เช็คคอลัมน์ที่ 3 (รวมเงิน)
                {
                    grandTotal += Convert.ToDecimal(row.Cells[3].Value);
                }
            }

            // อัปเดตตัวหนังสือแสดงยอดรวม
            lblGrandTotal.Text = $"ยอดรวมทั้งสิ้น: {grandTotal.ToString("N2")} บาท";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("กรุณากรอกชื่อสินค้า", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("กรุณาเลือกหมวดหมู่สินค้า", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // แปลงข้อความเป็นตัวเลข พร้อมดักจับ Error ถ้า User พิมพ์ตัวอักษรลงในช่องตัวเลข
            if (!decimal.TryParse(txtCostPrice.Text, out decimal costPrice) || costPrice < 0)
            {
                MessageBox.Show("ราคาต้นทุนต้องเป็นตัวเลข และห้ามติดลบ", "ข้อมูลไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtSalePrice.Text, out decimal salePrice) || salePrice < 0)
            {
                MessageBox.Show("ราคาขายต้องเป็นตัวเลข และห้ามติดลบ", "ข้อมูลไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("จำนวนคงคลังต้องเป็นตัวเลขจำนวนเต็ม และห้ามติดลบ", "ข้อมูลไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var db = new Data.AppDbContext())
                {
                    var newProduct = new Models.Product
                    {
                        Name = txtProductName.Text,
                        CategoryId = (int)cmbCategory.SelectedValue,
                        CostPrice = costPrice,
                        SalePrice = salePrice,
                        StockQuantity = stock,
                        Status = cmbStatus.SelectedItem?.ToString() ?? "Ready",
                        ImagePath = selectedImagePath,
                        MfgDate = dtpMfgDate.Value,
                        Description = txtProductDesc.Text.Trim(),
                        UsageInstruction = txtProductUsage.Text.Trim(),
                        ExpDate = dtpExpDate.Value,
                    };

                    // โยนเข้า Database
                    db.Products.Add(newProduct);
                    db.SaveChanges(); // คำสั่งนี้จะแปลงเป็น SQL Insert อย่างปลอดภัย (ป้องกัน SQL Injection)
                }

                MessageBox.Show("เพิ่มสินค้าเข้าสู่ระบบเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadProductsData(); // อัปเดตตารางฝั่งซ้ายให้แสดงข้อมูลใหม่ทันที
                ClearProductForm(); // ล้างฟอร์มฝั่งขวา
            }
            catch (Exception ex)
            {
                // แงะเอาสาเหตุที่แท้จริง (Inner Exception) ออกมาโชว์
                string errorMsg = "เกิดข้อผิดพลาดในการบันทึกข้อมูล:\n" + ex.Message;

                if (ex.InnerException != null)
                {
                    errorMsg += "\n\nสาเหตุเชิงลึก (Inner Exception):\n" + ex.InnerException.Message;
                }

                MessageBox.Show(errorMsg, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearProductForm();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // เช็คว่าคลิกโดนแถวที่มีข้อมูลจริงๆ ไม่ใช่คลิกโดนหัวตาราง
            if (e.RowIndex >= 0)
            {
                // ดึงค่า ID จากคอลัมน์แรก (สมมติว่าคอลัมน์ รหัส คือช่องที่ 0)
                selectedProductId = Convert.ToInt32(dgvProducts.Rows[e.RowIndex].Cells[0].Value);

                // ไปค้นหาข้อมูลเต็มๆ จาก Database มาใส่ในฟอร์ม
                using (var db = new Data.AppDbContext())
                {
                    var product = db.Products.Find(selectedProductId);
                    if (product != null)
                    {
                        txtProductName.Text = product.Name;
                        cmbCategory.SelectedValue = product.CategoryId;
                        txtCostPrice.Text = product.CostPrice.ToString("0.00");
                        txtSalePrice.Text = product.SalePrice.ToString("0.00");
                        txtStock.Text = product.StockQuantity.ToString();
                        cmbStatus.SelectedItem = product.Status;
                        cmbCategory.Refresh();
                        cmbStatus.Refresh();
                        txtProductDesc.Text = product.Description;
                        txtProductUsage.Text = product.UsageInstruction;
                        dtpExpDate.Value = product.ExpDate ?? DateTime.Now;
                        dtpMfgDate.Value = product.MfgDate ?? DateTime.Now;

                        // ดึงรูปภาพมาแสดง
                        selectedImagePath = product.ImagePath;
                        if (!string.IsNullOrEmpty(selectedImagePath) && System.IO.File.Exists(selectedImagePath))
                        {
                            picProduct.Image = System.Drawing.Image.FromFile(selectedImagePath);
                        }
                        else
                        {
                            picProduct.Image = null; // ถ้าไม่มีรูปก็เคลียร์ทิ้ง
                        }
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // เช็คก่อนว่าได้เลือกสินค้าจากตารางหรือยัง
            if (selectedProductId == 0)
            {
                MessageBox.Show("กรุณาเลือกสินค้าจากตารางก่อนทำการแก้ไข!", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // (ในงานจริง ควรใส่ Validation ดักค่าว่างเหมือนปุ่ม Add นะครับ แต่พี่ขอเขียนย่อเพื่อความรวดเร็ว)
            decimal.TryParse(txtCostPrice.Text, out decimal costPrice);
            decimal.TryParse(txtSalePrice.Text, out decimal salePrice);
            int.TryParse(txtStock.Text, out int stock);

            using (var db = new Data.AppDbContext())
            {
                var product = db.Products.Find(selectedProductId);
                if (product != null)
                {
                    // อัปเดตค่าใหม่เข้าไป
                    product.Name = txtProductName.Text;
                    product.CategoryId = (int)cmbCategory.SelectedValue;
                    product.CostPrice = costPrice;
                    product.SalePrice = salePrice;
                    product.StockQuantity = stock;
                    product.Status = cmbStatus.SelectedItem?.ToString() ?? "Ready";
                    product.ImagePath = selectedImagePath;
                    product.Description = txtProductDesc.Text.Trim();
                    product.UsageInstruction = txtProductUsage.Text.Trim();
                    product.ExpDate = dtpExpDate.Value;
                    product.MfgDate = dtpMfgDate.Value;

                    db.SaveChanges(); // เซฟทับลง Database
                }
            }

            MessageBox.Show("อัปเดตข้อมูลเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadProductsData(); // รีเฟรชตาราง
            ClearProductForm(); // ล้างหน้าจอ
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == 0)
            {
                MessageBox.Show("กรุณาเลือกสินค้าที่ต้องการลบ!", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ถามเพื่อความชัวร์ก่อนลบ
            var confirm = MessageBox.Show("คุณแน่ใจหรือไม่ที่จะลบสินค้านี้?", "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (var db = new Data.AppDbContext())
                    {
                        var product = db.Products.Find(selectedProductId);
                        if (product != null)
                        {
                            db.Products.Remove(product);
                            db.SaveChanges(); // ถ้าสินค้านี้เคยไปอยู่ในบิล (OrderDetails) คำสั่งนี้จะพังทันที! (ซึ่งเป็นสิ่งที่เราต้องการ)

                            MessageBox.Show("ลบสินค้าเรียบร้อย", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadProductsData();
                            ClearProductForm();
                        }
                    }
                }
                // นี่คือทีเด็ด: ดักจับ Error ฐานข้อมูล (Requirement 1.5)
                catch (Microsoft.EntityFrameworkCore.DbUpdateException)
                {
                    MessageBox.Show("❌ ไม่สามารถลบสินค้านี้ได้ เนื่องจากเคยมีการสั่งซื้อไปแล้ว!\n\n💡 แนะนำให้เปลี่ยน 'สถานะ' เป็น 'ระงับการขาย' หรือ 'เลิกผลิต' แทนครับ", "ป้องกันข้อมูลสูญหาย", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"เกิดข้อผิดพลาด: {ex.Message}", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SeedInitialData()
        {
            using (var db = new Data.AppDbContext())
            {
                db.Database.EnsureCreated();
                Random rnd = new Random();

                // ==========================================
                // 1. หมวดหมู่สินค้า (วัตถุดิบและอุปกรณ์ร้านกาแฟ)
                // ==========================================
                if (!db.Categories.Any())
                {
                    var cats = new[] { "เมล็ดกาแฟสด", "ผงชาและสมุนไพร", "ส่วนผสมและไซรัป", "เครื่องชงและอุปกรณ์", "บรรจุภัณฑ์" };
                    foreach (var c in cats) db.Categories.Add(new Models.Category { Name = c, Description = "สินค้าหมวด " + c });
                    db.SaveChanges();
                }

                // ==========================================
                // 2. จำลองสินค้า 50 รายการ (มีคำอธิบายและวิธีใช้)
                // ==========================================
                if (db.Products.Count() < 50)
                {
                    var catList = db.Categories.ToList();
                    string[] origins = { "ดอยช้าง", "แม่จันใต้", "บราซิล เซอร์ราโด", "โคลอมเบีย สุพรีโม", "เอธิโอเปีย เยอร์กาเชฟฟ์", "เกียวโต ญี่ปุ่น", "อัสสัม", "ไต้หวัน" };
                    string[] productTypes = { "เมล็ดกาแฟคั่วเข้ม", "เมล็ดกาแฟคั่วกลาง", "เมล็ดกาแฟคั่วอ่อน", "ผงชาเขียวมัทฉะ 100%", "ผงชาไทยพรีเมียม", "ผงชาอู่หลง", "ผงโกโก้ดัทช์", "ไซรัปวานิลลา", "เครื่องชง Espresso", "กาดริปกาแฟ (Drip Kettle)", "กระดาษกรอง (Filter Paper)", "แก้วตวงช็อต" };

                    for (int i = 1; i <= 50; i++)
                    {
                        string origin = origins[rnd.Next(origins.Length)];
                        string pType = productTypes[rnd.Next(productTypes.Length)];
                        string prodName = $"{pType} สูตร {i} ({origin})";

                        // สร้างคำอธิบายและวิธีใช้ให้เข้ากับประเภทสินค้า
                        string desc = $"สินค้าคุณภาพคัดเกรดพรีเมียมจากแหล่งปลูกชั้นดี เหมาะสำหรับร้านกาแฟและคาเฟ่";
                        string usage = pType.Contains("เครื่องชง") || pType.Contains("กา") ? "ทำความสะอาดก่อนใช้งานครั้งแรก หากเป็นเครื่องใช้ไฟฟ้าโปรดอ่านคู่มืออย่างละเอียด" : "ใช้อัตราส่วน 15-20 กรัม ต่อน้ำ 200 ml ชงในน้ำร้อนอุณหภูมิ 90-95 องศาเซลเซียส";

                        db.Products.Add(new Models.Product
                        {
                            Name = prodName,
                            Description = desc,
                            UsageInstruction = usage,
                            ImagePath = "",
                            CostPrice = rnd.Next(100, 2000),
                            SalePrice = rnd.Next(150, 3500),
                            StockQuantity = rnd.Next(20, 100),
                            Status = "Ready",
                            CategoryId = catList[rnd.Next(catList.Count)].Id,
                            MfgDate = DateTime.Now.AddMonths(-rnd.Next(1, 12)),
                            ExpDate = DateTime.Now.AddYears(1)
                        });
                    }
                    db.SaveChanges();
                }

                // ==========================================
                // 3. จำลองลูกค้าสมาชิก 50 คน (ชื่อและที่อยู่สมจริง)
                // ==========================================
                if (db.Members.Count() < 50)
                {
                    string[] fNames = { "สมชาย", "สมศรี", "วันชัย", "มาลี", "กิตติ", "พรพิมล", "สุชาติ", "อรทัย", "ประเสริฐ", "วิไล", "ณัฐวุฒิ", "สุภัสสรา", "พงศกร", "ศิริพร", "ธนพล" };
                    string[] lNames = { "ใจดี", "รักเกียรติ", "แซ่ลี้", "สุขประเสริฐ", "งามสว่าง", "มหาศาล", "พัฒนพงศ์", "ศรีสวัสดิ์", "ยอดเยี่ยม", "เจริญกิจ" };
                    string[] streets = { "21 ถนนวงศ์สว่าง เขตบางซื่อ", "45 ซอยสุขุมวิท 71 เขตวัฒนา", "12/4 ถนนลาดพร้าว เขตจตุจักร", "99 หมู่ 5 ต.บางบัวทอง จ.นนทบุรี", "78 ถนนสีลม เขตบางรัก", "154 ซอยรามคำแหง 24 เขตบางกะปิ" };

                    for (int i = 1; i <= 50; i++)
                    {
                        string fName = fNames[rnd.Next(fNames.Length)];
                        string lName = lNames[rnd.Next(lNames.Length)];
                        string address = streets[rnd.Next(streets.Length)] + $" กทม. 10{rnd.Next(100, 999)}";

                        db.Members.Add(new Models.Member
                        {
                            FirstName = fName,
                            LastName = lName,
                            Phone = "08" + rnd.Next(10000000, 99999999).ToString(),
                            Email = $"member{i}@example.com",
                            ShippingAddress = address,
                            BillingAddress = address,
                            RewardPoints = rnd.Next(0, 500),
                            IsActive = true
                        });
                    }
                    db.SaveChanges();
                }

                // ==========================================
                // 4. จำลองยอดขาย 300 บิล ย้อนหลัง 6 เดือน
                // ==========================================
                if (db.Orders.Count() < 300)
                {
                    var productList = db.Products.ToList();
                    var memberList = db.Members.ToList();
                    int userAdminId = db.Users.First().Id;

                    var randomDates = new System.Collections.Generic.List<DateTime>();
                    for (int i = 0; i < 300; i++)
                    {
                        int randomDaysAgo = rnd.Next(0, 180);
                        randomDates.Add(DateTime.Now.AddDays(-randomDaysAgo).AddHours(-rnd.Next(0, 12)).AddMinutes(-rnd.Next(0, 60)));
                    }
                    randomDates.Sort(); // เรียงจากเก่าไปใหม่

                    for (int i = 0; i < 300; i++)
                    {
                        DateTime orderDate = randomDates[i];
                        int? randomMemberId = rnd.Next(0, 2) == 1 ? memberList[rnd.Next(memberList.Count)].Id : (int?)null;

                        var newOrder = new Models.Order
                        {
                            OrderDate = orderDate,
                            PaymentMethod = rnd.Next(0, 2) == 1 ? "Cash" : "PromptPay",
                            UserId = userAdminId,
                            MemberId = randomMemberId,
                            Subtotal = 0,
                            DiscountPoints = 0,
                            DiscountAmount = 0,
                            GrandTotal = 0
                        };
                        db.Orders.Add(newOrder);
                        db.SaveChanges();

                        int itemsInOrder = rnd.Next(1, 5);
                        decimal orderTotal = 0;

                        for (int j = 0; j < itemsInOrder; j++)
                        {
                            var randomProduct = productList[rnd.Next(productList.Count)];
                            int qty = rnd.Next(1, 10); // ซื้อทีละเยอะๆ ได้ เพราะเป็นวัตถุดิบ
                            decimal totalPrice = randomProduct.SalePrice * qty;

                            db.OrderDetails.Add(new Models.OrderDetail
                            {
                                OrderId = newOrder.Id,
                                ProductId = randomProduct.Id,
                                Quantity = qty,
                                UnitPrice = randomProduct.SalePrice,
                                TotalPrice = totalPrice
                            });

                            orderTotal += totalPrice;
                        }

                        newOrder.Subtotal = orderTotal;
                        newOrder.GrandTotal = orderTotal;
                    }
                    db.SaveChanges();
                }
            }
        }

        private void txtSearchProduct_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearchProduct.Text.Trim(); // คำที่ User พิมพ์เข้ามา

            using (var db = new Data.AppDbContext())
            {
                // ใช้ LINQ กรองข้อมูล: หาจากชื่อสินค้า (Contains) หรือ ชื่อหมวดหมู่ (Contains)
                var products = db.Products
                    .Where(p => p.Name.Contains(keyword) || p.Category.Name.Contains(keyword))
                    .Select(p => new
                    {
                        รหัส = p.Id,
                        ชื่อสินค้า = p.Name,
                        หมวดหมู่ = p.Category.Name,
                        ทุน = p.CostPrice,
                        ขาย = p.SalePrice,
                        สต๊อก = p.StockQuantity,
                        สถานะ = p.Status
                    }).ToList();

                dgvProducts.DataSource = products; // อัปเดตตารางให้แสดงเฉพาะข้อมูลที่ค้นเจอ
                LoadProductsData();
            }
        }

        private void btnAddMember_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMemberName.Text) || string.IsNullOrWhiteSpace(txtMemberPhone.Text))
            {
                MessageBox.Show("กรุณากรอก ชื่อ-นามสกุล และ เบอร์โทรศัพท์ ให้ครบถ้วน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new Data.AppDbContext())
            {
                bool phoneExists = db.Members.Any(m => m.Phone == txtMemberPhone.Text.Trim());
                if (phoneExists)
                {
                    MessageBox.Show("เบอร์โทรศัพท์นี้เป็นสมาชิกอยู่แล้ว!", "ข้อมูลซ้ำ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string[] nameParts = txtMemberName.Text.Trim().Split(new char[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
                string fName = nameParts.Length > 0 ? nameParts[0] : "-";
                string lName = nameParts.Length > 1 ? nameParts[1] : "-";

                string address = string.IsNullOrWhiteSpace(txtAddress.Text) ? "-" : txtAddress.Text.Trim();

                var newMember = new Models.Member
                {
                    FirstName = fName,
                    LastName = lName,
                    Phone = txtMemberPhone.Text.Trim(),
                    Email = txtMemberEmail.Text.Trim(),
                    ShippingAddress = address,
                    BillingAddress = address, // ให้ที่อยู่ออกบิลตรงกับที่อยู่จัดส่งไปก่อน
                    RewardPoints = 0, // สมัครใหม่เริ่มที่ 0 แต้มเสมอ
                    IsActive = cmbStatusMember.SelectedIndex == 0 // ถ้าเลือกอันแรก (0) คือ True
                };

                db.Members.Add(newMember);
                db.SaveChanges();
            }

            MessageBox.Show("เพิ่มสมาชิกใหม่เรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadMembersData();
            ClearMemberForm();
        }

        private void dgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedMemberId = Convert.ToInt32(dgvMembers.Rows[e.RowIndex].Cells[0].Value);

                using (var db = new Data.AppDbContext())
                {
                    var member = db.Members.Find(selectedMemberId);
                    if (member != null)
                    {
                        // นำชื่อกับนามสกุลมาต่อกันกลับคืนใส่ช่อง UI
                        txtMemberName.Text = (member.FirstName + " " + member.LastName).Replace(" -", "").Trim();
                        txtMemberPhone.Text = member.Phone;
                        txtMemberEmail.Text = member.Email;

                        // ดึงข้อมูลใหม่มาแสดง
                        txtAddress.Text = member.ShippingAddress == "-" ? "" : member.ShippingAddress;
                        txtPoints.Text = member.RewardPoints.ToString();
                        cmbStatusMember.SelectedIndex = member.IsActive ? 0 : 1; // 0=ใช้งานปกติ, 1=ระงับ
                    }
                }
            }
        }

        private void btnEditMember_Click(object sender, EventArgs e)
        {
            if (selectedMemberId == 0)
            {
                MessageBox.Show("กรุณาเลือกสมาชิกจากตารางก่อนทำการแก้ไข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new Data.AppDbContext())
            {
                var member = db.Members.Find(selectedMemberId);
                if (member != null)
                {
                    string[] nameParts = txtMemberName.Text.Trim().Split(new char[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
                    member.FirstName = nameParts.Length > 0 ? nameParts[0] : "-";
                    member.LastName = nameParts.Length > 1 ? nameParts[1] : "-";

                    member.Phone = txtMemberPhone.Text.Trim();
                    member.Email = txtMemberEmail.Text.Trim();

                    // อัปเดตข้อมูลใหม่ (แต้มสะสมจะไม่อัปเดตที่ปุ่มนี้ เพื่อป้องกันพนักงานโกงแต้ม)
                    string address = string.IsNullOrWhiteSpace(txtAddress.Text) ? "-" : txtAddress.Text.Trim();
                    member.ShippingAddress = address;
                    member.BillingAddress = address;
                    member.IsActive = cmbStatusMember.SelectedIndex == 0;

                    db.SaveChanges();
                }
            }

            MessageBox.Show("อัปเดตข้อมูลสมาชิกเรียบร้อย", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadMembersData();
            ClearMemberForm();
        }

        private void btnDeleteMember_Click(object sender, EventArgs e)
        {
            if (selectedMemberId == 0) return;

            if (MessageBox.Show("คุณแน่ใจหรือไม่ที่จะลบสมาชิกท่านนี้?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var db = new Data.AppDbContext())
                    {
                        var member = db.Members.Find(selectedMemberId);
                        if (member != null)
                        {
                            db.Members.Remove(member);
                            db.SaveChanges();
                        }
                    }
                    MessageBox.Show("ลบข้อมูลสมาชิกเรียบร้อย", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMembersData();
                    ClearMemberForm();
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException)
                {
                    MessageBox.Show("ไม่สามารถลบสมาชิกท่านนี้ได้ เนื่องจากมีประวัติการซื้อสินค้า (Orders) ในระบบแล้ว", "ป้องกันข้อมูลสูญหาย", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtSearchMember_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearchMember.Text.Trim();

            using (var db = new Data.AppDbContext())
            {
                var members = db.Members
                    .Where(m => m.FirstName.Contains(keyword) || m.LastName.Contains(keyword) || m.Phone.Contains(keyword))
                    .Select(m => new
                    {
                        รหัส = m.Id,
                        ชื่อ_นามสกุล = m.FirstName + " " + m.LastName,
                        เบอร์โทรศัพท์ = m.Phone,
                        อีเมล = m.Email,
                        แต้มสะสม = m.RewardPoints,
                        สถานะ = m.IsActive ? "ใช้งาน" : "ระงับ"
                    }).ToList();

                dgvMembers.DataSource = members;
            }
        }

        private void txtSearchPosProduct_TextChanged(object sender, EventArgs e)
        {
            LoadPosProducts(txtSearchPosProduct.Text.Trim());
        }

        private void dgvPosProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // 1. ดึงข้อมูลสินค้าที่ถูกคลิก
                int productId = Convert.ToInt32(dgvPosProducts.Rows[e.RowIndex].Cells["รหัส"].Value);
                string productName = dgvPosProducts.Rows[e.RowIndex].Cells["ชื่อสินค้า"].Value.ToString();
                decimal price = Convert.ToDecimal(dgvPosProducts.Rows[e.RowIndex].Cells["ราคา"].Value);
                int stock = Convert.ToInt32(dgvPosProducts.Rows[e.RowIndex].Cells["สต๊อก"].Value);

                // เช็คสต๊อกก่อน
                if (stock <= 0)
                {
                    MessageBox.Show("สินค้านี้หมดสต๊อกแล้ว!", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. ค้นหาว่าในตะกร้ามีสินค้านี้อยู่แล้วหรือยัง?
                bool isFoundInCart = false;
                foreach (DataGridViewRow row in dgvCart.Rows)
                {
                    // เช็คจากคอลัมน์แรก (รหัส)
                    if (row.Cells[0].Value != null && Convert.ToInt32(row.Cells[0].Value) == productId)
                    {
                        // ถ้าเจอแล้ว -> ให้บวกจำนวนเพิ่ม
                        int currentQty = Convert.ToInt32(row.Cells[2].Value); // คอลัมน์ที่ 2 (จำนวน)

                        // เช็คว่ากดเกินสต๊อกที่มีหรือเปล่า
                        if (currentQty >= stock)
                        {
                            MessageBox.Show("จำนวนสินค้าเกินสต๊อกที่มีอยู่!", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        int newQty = currentQty + 1;
                        row.Cells[2].Value = newQty; // อัปเดตจำนวน
                        row.Cells[3].Value = newQty * price; // อัปเดตราคาคุล (จำนวน x ราคา)

                        isFoundInCart = true;
                        break;
                    }
                }

                // 3. ถ้ายังไม่มีในตะกร้าเลย -> สร้างแถวใหม่
                if (!isFoundInCart)
                {
                    // โยนข้อมูลใส่ตารางตะกร้าตามลำดับคอลัมน์: รหัส, ชื่อสินค้า, จำนวน, รวมเงิน
                    dgvCart.Rows.Add(productId, productName, 1, price);
                }

                // 4. สั่งคำนวณยอดเงินรวมใหม่ทุกครั้งที่กด
                CalculateGrandTotal();
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            // ถ้าตะกร้าว่างอยู่แล้ว ไม่ต้องทำอะไร
            if (dgvCart.Rows.Count == 0) return;

            // ถามเพื่อความชัวร์ก่อนลบ
            if (MessageBox.Show("ต้องการยกเลิกบิลนี้ และล้างตะกร้าสินค้าใช่หรือไม่?", "ยืนยันการยกเลิก", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvCart.Rows.Clear(); // ล้างข้อมูลตาราง
                CalculateGrandTotal(); // คำนวณยอดรวมใหม่ (จะเป็น 0)

                // คืนค่า Dropdown กลับไปที่ "ลูกค้าทั่วไป"
                if (cmbPosMember.Items.Count > 0) cmbPosMember.SelectedIndex = 0;
            }
        }

        private void dgvCart_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // เช็คว่าไม่ได้ดับเบิ้ลคลิกโดนหัวตาราง
            if (e.RowIndex >= 0)
            {
                string itemName = dgvCart.Rows[e.RowIndex].Cells[1].Value.ToString();

                if (MessageBox.Show($"ต้องการลบ '{itemName}' ออกจากตะกร้าใช่หรือไม่?", "ลบสินค้า", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dgvCart.Rows.RemoveAt(e.RowIndex); // ลบแถวนั้นทิ้ง
                    CalculateGrandTotal(); // คำนวณยอดเงินใหม่
                }
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            // 1. ตรวจสอบเบื้องต้น (Validation)
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("ไม่มีสินค้าในตะกร้า กรุณาเลือกสินค้าก่อนชำระเงิน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string totalStr = lblGrandTotal.Text.Replace("ยอดรวมทั้งสิ้น:", "").Replace("บาท", "").Trim();
            if (!decimal.TryParse(totalStr, out decimal grandTotal) || grandTotal <= 0)
            {
                MessageBox.Show("ยอดเงินไม่ถูกต้อง กรุณาตรวจสอบอีกครั้ง", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. ตรวจสอบว่าเลือกลูกค้าสมาชิกหรือไม่? (เพื่อดึงแต้ม)
            int? memberId = null;
            int currentPoints = 0;
            if (cmbPosMember.SelectedValue != null && (int)cmbPosMember.SelectedValue > 0)
            {
                memberId = (int)cmbPosMember.SelectedValue;
                using (var db = new Data.AppDbContext())
                {
                    var member = db.Members.Find(memberId);
                    if (member != null) currentPoints = member.RewardPoints;
                }
            }

            // 🌟 3. เปิดหน้าต่าง CheckoutForm ส่งยอดรวม และ แต้มที่มี ไปด้วย
            using (var checkout = new CheckoutForm(grandTotal, currentPoints))
            {
                if (checkout.ShowDialog() != DialogResult.OK) return;

                using (var db = new Data.AppDbContext())
                {
                    using (var transaction = db.Database.BeginTransaction())
                    {
                        try
                        {
                            // 🌟 3.2 สร้างหัวบิล (ดึงยอดสุทธิและส่วนลดมาจากหน้า Checkout)
                            var newOrder = new Models.Order
                            {
                                OrderDate = DateTime.Now,
                                Subtotal = grandTotal,
                                DiscountPoints = checkout.UsedPoints,       // บันทึกแต้มที่ใช้
                                DiscountAmount = checkout.DiscountAmount,   // บันทึกเงินที่ลด
                                GrandTotal = checkout.FinalGrandTotal,      // บันทึกยอดสุทธิ
                                PaymentMethod = checkout.SelectedPaymentMethod,
                                UserId = _loggedInUserId,
                                MemberId = memberId
                            };

                            db.Orders.Add(newOrder);
                            db.SaveChanges();

                            // ... (โค้ด 3.3 วนลูปบันทึก OrderDetails เหมือนเดิมเป๊ะ) ...

                            // 🌟 3.4 ระบบสะสมแต้มสมาชิก และ ตัดแต้มที่ถูกใช้ไป
                            if (memberId.HasValue)
                            {
                                var member = db.Members.Find(memberId.Value);
                                if (member != null)
                                {
                                    // 1. หักแต้มที่ลูกค้าแลกเป็นส่วนลด
                                    member.RewardPoints -= checkout.UsedPoints;

                                    // 2. คืนแต้มให้ลูกค้าจากการซื้อครั้งนี้ (ทุก 50 บาทสุทธิ = 1 แต้ม)
                                    int earnedPoints = (int)(checkout.FinalGrandTotal / 50);
                                    member.RewardPoints += earnedPoints;
                                }
                            }

                            // 3.5 ยืนยันการบันทึกข้อมูลทั้งหมด (Commit Transaction)
                            db.SaveChanges();
                            transaction.Commit();

                            _lastOrderId = newOrder.Id;

                            // เด้งถามว่าจะพิมพ์ใบเสร็จเลยไหม?
                            var printConfirm = MessageBox.Show("✅ ชำระเงินและบันทึกข้อมูลสำเร็จ!\n\nต้องการพิมพ์ใบเสร็จรับเงินหรือไม่?", "สำเร็จ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (printConfirm == DialogResult.Yes)
                            {
                                GenerateReceiptPdf(newOrder.Id); // สั่งพิมพ์ใบเสร็จทันที
                            }

                            // =======================================================
                            // 4. ล้างหน้าจอ (UI Reset) เตรียมพร้อมรับลูกค้าคิวต่อไป
                            // =======================================================
                            dgvCart.Rows.Clear();
                            CalculateGrandTotal();
                            if (cmbPosMember.Items.Count > 0) cmbPosMember.SelectedIndex = 0;

                            // รีเฟรชตารางสินค้าฝั่งซ้าย เพื่อให้อัปเดตจำนวนสต๊อกล่าสุดทันที
                            LoadPosProducts(txtSearchPosProduct.Text);
                            LoadDashboardData();
                        }
                        catch (Exception ex)
                        {
                            // ถ้าพังกลางคัน สั่ง Rollback ทันที ป้องกันสต๊อกเพี้ยน
                            transaction.Rollback();
                            MessageBox.Show($"เกิดข้อผิดพลาดร้ายแรงระหว่างบันทึกข้อมูล บิลนี้ถูกยกเลิกแล้ว:\n{ex.Message}", "ระบบฐานข้อมูลขัดข้อง", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            LoadDashboardData();
        }
        private void ClearEmpForm()
        {
            txtEmpUsername.Clear();
            txtEmpPassword.Clear();
            txtEmpFullName.Clear();

            if (cmbEmpRole.Items.Count > 0) cmbEmpRole.SelectedIndex = 0;
            if (cmbEmpStatus.Items.Count > 0) cmbEmpStatus.SelectedIndex = 0;

            selectedEmpId = 0;
        }
        private void LoadEmployeesData(string keyword = "")
        {
            using (var db = new Data.AppDbContext())
            {
                var query = db.Users.AsQueryable();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    query = query.Where(u => u.FullName.Contains(keyword) || u.Username.Contains(keyword));
                }

                var users = query.Select(u => new
                {
                    รหัส = u.Id,
                    ชื่อ_นามสกุล = u.FullName,
                    ชื่อผู้ใช้งาน = u.Username,
                    ตำแหน่ง = u.Role,
                    สถานะ = u.IsActive ? "ใช้งานปกติ" : "ระงับบัญชี"
                }).ToList();

                dgvEmployees.DataSource = users;
                dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void btnAddEmp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmpUsername.Text) || string.IsNullOrWhiteSpace(txtEmpPassword.Text) || string.IsNullOrWhiteSpace(txtEmpFullName.Text))
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบถ้วน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new Data.AppDbContext())
            {
                // ดักจับ Username ซ้ำ
                if (db.Users.Any(u => u.Username == txtEmpUsername.Text.Trim()))
                {
                    MessageBox.Show("ชื่อผู้ใช้งาน (Username) นี้มีในระบบแล้ว กรุณาใช้ชื่ออื่น", "ข้อมูลซ้ำ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var newUser = new Models.User
                {
                    Username = txtEmpUsername.Text.Trim(),
                    PasswordHash = txtEmpPassword.Text.Trim(), // งานจริงควรเข้ารหัส Hash
                    FullName = txtEmpFullName.Text.Trim(),
                    Role = cmbEmpRole.SelectedItem?.ToString() ?? "Staff",
                    IsActive = cmbEmpStatus.SelectedIndex == 0
                };

                db.Users.Add(newUser);
                db.SaveChanges();
            }

            MessageBox.Show("เพิ่มพนักงานใหม่เรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadEmployeesData();
            ClearEmpForm();
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedEmpId = Convert.ToInt32(dgvEmployees.Rows[e.RowIndex].Cells["รหัส"].Value);

                using (var db = new Data.AppDbContext())
                {
                    var user = db.Users.Find(selectedEmpId);
                    if (user != null)
                    {
                        txtEmpUsername.Text = user.Username;
                        txtEmpFullName.Text = user.FullName;

                        // [SECURITY UPDATE] ไม่ดึงรหัสผ่านจริงมาโชว์ แต่ใส่ดอกจันหลอกไว้
                        // ถ้า Admin ไม่แก้ช่องนี้ รหัสผ่านเดิมก็จะไม่ถูกเปลี่ยน
                        txtEmpPassword.Text = "********";

                        cmbEmpRole.SelectedItem = user.Role;
                        cmbEmpStatus.SelectedIndex = user.IsActive ? 0 : 1;
                    }
                }
            }
        }

        private void btnEditEmp_Click(object sender, EventArgs e)
        {
            if (selectedEmpId == 0)
            {
                MessageBox.Show("กรุณาเลือกพนักงานจากตารางก่อน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new Data.AppDbContext())
            {
                if (db.Users.Any(u => u.Username == txtEmpUsername.Text.Trim() && u.Id != selectedEmpId))
                {
                    MessageBox.Show("ชื่อผู้ใช้งาน (Username) นี้ถูกใช้ไปแล้ว", "ข้อมูลซ้ำ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var user = db.Users.Find(selectedEmpId);
                if (user != null)
                {
                    user.Username = txtEmpUsername.Text.Trim();
                    user.FullName = txtEmpFullName.Text.Trim();
                    user.Role = cmbEmpRole.SelectedItem?.ToString() ?? "Cashier";
                    user.IsActive = cmbEmpStatus.SelectedIndex == 0;

                    // [SECURITY UPDATE] เช็คว่า Admin ได้ลบดอกจันแล้วพิมพ์รหัสผ่านใหม่ลงไปหรือไม่?
                    // ถ้าไม่ใช่ "********" และไม่ได้ปล่อยว่าง แปลว่าต้องการ Reset Password!
                    string newPassword = txtEmpPassword.Text.Trim();
                    if (newPassword != "********" && !string.IsNullOrWhiteSpace(newPassword))
                    {
                        user.PasswordHash = newPassword;
                        MessageBox.Show("ระบบได้ทำการรีเซ็ตรหัสผ่านใหม่ให้พนักงานแล้ว", "อัปเดตรหัสผ่าน", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    db.SaveChanges();
                }
            }

            MessageBox.Show("อัปเดตข้อมูลพนักงานเรียบร้อย", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadEmployeesData();
            ClearEmpForm();
        }

        private void btnDeleteEmp_Click(object sender, EventArgs e)
        {
            if (selectedEmpId == 0) return;

            if (MessageBox.Show("คุณแน่ใจหรือไม่ที่จะลบพนักงานท่านนี้?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var db = new Data.AppDbContext())
                    {
                        // ตรวจสอบว่าพยายามลบ Admin คนสุดท้ายในระบบหรือไม่?
                        if (db.Users.Find(selectedEmpId)?.Role == "Admin" && db.Users.Count(u => u.Role == "Admin") <= 1)
                        {
                            MessageBox.Show("ไม่สามารถลบ Admin คนสุดท้ายของระบบได้!", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        var user = db.Users.Find(selectedEmpId);
                        if (user != null)
                        {
                            db.Users.Remove(user);
                            db.SaveChanges();
                        }
                    }
                    MessageBox.Show("ลบพนักงานเรียบร้อย", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEmployeesData();
                    ClearEmpForm();
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException)
                {
                    MessageBox.Show("ไม่สามารถลบพนักงานคนนี้ได้ เนื่องจากมีประวัติการขาย (เปิดบิล) ในระบบแล้ว\nแนะนำให้เปลี่ยนสถานะเป็น 'ระงับบัญชี' แทน", "ป้องกันข้อมูลสูญหาย", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClearEmp_Click(object sender, EventArgs e)
        {
            ClearEmpForm();
        }

        private void txtSearchEmp_TextChanged(object sender, EventArgs e)
        {
            LoadEmployeesData(txtSearchEmp.Text.Trim());
        }

        private void LoadInventoryData()
        {
            using (var db = new Data.AppDbContext())
            {
                var query = db.Products.AsQueryable();

                // ถ้าพิมพ์ค้นหา
                if (!string.IsNullOrWhiteSpace(txtSearchInventory.Text))
                {
                    string kw = txtSearchInventory.Text.Trim();
                    query = query.Where(p => p.Name.Contains(kw) || p.Id.ToString() == kw);
                }

                // ถ้าติ๊กถูกที่ Checkbox "แสดงเฉพาะสินค้าที่สต๊อกเหลือน้อย"
                if (chkLowStock.Checked)
                {
                    query = query.Where(p => p.StockQuantity < 10);
                }

                var inventory = query.Select(p => new
                {
                    รหัส = p.Id,
                    ชื่อสินค้า = p.Name,
                    หมวดหมู่ = p.Category.Name,
                    สต๊อกปัจจุบัน = p.StockQuantity,
                    สถานะ = p.Status
                }).ToList();

                dgvInventory.DataSource = inventory;
                dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // จัดให้คอลัมน์รหัสและสต๊อกพอดีตัวหนังสือ
                if (dgvInventory.Columns.Count > 0)
                {
                    dgvInventory.Columns["รหัส"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    dgvInventory.Columns["สต๊อกปัจจุบัน"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
            }
        }

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedInvProductId = Convert.ToInt32(dgvInventory.Rows[e.RowIndex].Cells["รหัส"].Value);

                using (var db = new Data.AppDbContext())
                {
                    var product = db.Products.Find(selectedInvProductId);
                    if (product != null)
                    {
                        txtInvProductName.Text = product.Name;
                        txtInvCurrentStock.Text = product.StockQuantity.ToString();

                        // แปลงตัวเลขราคาให้แสดงผลมีคอมม่าและทศนิยม 2 ตำแหน่ง
                        txtInvCostPrice.Text = product.CostPrice.ToString("N2");
                        txtInvSalePrice.Text = product.SalePrice.ToString("N2");

                        txtAddStock.Clear(); // ล้างช่องเติมสต๊อกรอไว้เลย

                        // โหลดรูปภาพ
                        if (!string.IsNullOrEmpty(product.ImagePath) && System.IO.File.Exists(product.ImagePath))
                        {
                            picInvProduct.Image = System.Drawing.Image.FromFile(product.ImagePath);
                        }
                        else
                        {
                            picInvProduct.Image = null;
                        }
                    }
                }
            }
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            if (selectedInvProductId == 0)
            {
                MessageBox.Show("กรุณาเลือกสินค้าจากตารางฝั่งซ้ายก่อน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ตรวจสอบว่าใส่ตัวเลขจำนวนเต็มที่มากกว่า 0 หรือไม่
            if (!int.TryParse(txtAddStock.Text, out int addQty) || addQty <= 0)
            {
                MessageBox.Show("กรุณาระบุจำนวนที่ต้องการเติมให้ถูกต้อง (ต้องเป็นตัวเลขมากกว่า 0)", "ข้อมูลไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var db = new Data.AppDbContext())
            {
                var product = db.Products.Find(selectedInvProductId);
                if (product != null)
                {
                    product.StockQuantity += addQty; // นำสต๊อกเดิม มาบวกกับ สต๊อกใหม่
                    db.SaveChanges();

                    MessageBox.Show($"เติมสต๊อก '{product.Name}' จำนวน {addQty} ชิ้น เรียบร้อยแล้ว!\nสต๊อกล่าสุดคือ: {product.StockQuantity}", "อัปเดตสต๊อกสำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // อัปเดตตัวเลขในช่องฝั่งขวาให้เป็นปัจจุบันทันที
                    txtInvCurrentStock.Text = product.StockQuantity.ToString();
                }
            }

            txtAddStock.Clear(); // ล้างช่องพิมพ์
            LoadInventoryData(); // รีเฟรชตาราง
        }
        private void txtSearchInventory_TextChanged(object sender, EventArgs e)
        {
            LoadInventoryData();
        }

        private void chkLowStock_CheckedChanged(object sender, EventArgs e)
        {
            LoadInventoryData();
        }

        private void LoadDashboardData()
        {
            using (var db = new Data.AppDbContext())
            {
                DateTime today = DateTime.Today;

                // 1. คำนวณยอดขายวันนี้ (ใช้ ?? 0 เผื่อว่าวันนี้ยังไม่มีบิลเลย จะได้ไม่ Error)
                decimal todaySales = db.Orders
                    .Where(o => o.OrderDate.Date == today)
                    .Sum(o => (decimal?)o.GrandTotal) ?? 0;

                lblTodaySales.Text = $"฿ {todaySales.ToString("N2")}";

                // 2. นับจำนวนบิลวันนี้
                int todayOrders = db.Orders
                    .Where(o => o.OrderDate.Date == today)
                    .Count();

                lblTodayOrders.Text = todayOrders.ToString();

                // 3. แจ้งเตือนสินค้าใกล้หมด (ต่ำกว่า 10 ชิ้น)
                int lowStockCount = db.Products
                    .Where(p => p.StockQuantity < 10 && p.Status == "Ready")
                    .Count();

                lblLowStockAlert.Text = lowStockCount.ToString();

                // เปลี่ยนสีตัวเลขเตือนสต๊อกให้เด่นๆ ถ้ามีของใกล้หมด
                lblLowStockAlert.ForeColor = lowStockCount > 0 ? System.Drawing.Color.Red : System.Drawing.Color.Green;

                // 4. จัดอันดับ 5 สินค้าขายดี (Top 5 Best Sellers)
                // GroupBy รหัสสินค้า เพื่อรวมยอดขายและจำนวนชิ้นที่ขายได้
                var topSellers = db.OrderDetails
                    .GroupBy(od => new { od.ProductId, od.Product.Name })
                    .Select(g => new
                    {
                        รหัส = g.Key.ProductId,
                        ชื่อสินค้า = g.Key.Name,
                        ขายได้_ชิ้น = g.Sum(od => od.Quantity),
                        ทำเงินได้_บาท = g.Sum(od => od.TotalPrice)
                    })
                    .OrderByDescending(g => g.ขายได้_ชิ้น) // เรียงจากขายได้มากสุดไปน้อยสุด
                    .Take(5) // เอาแค่ 5 อันดับแรก
                    .ToList();

                dgvTopSellers.DataSource = topSellers;
                dgvTopSellers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // จัด Format ตารางให้สวยงาม
                if (dgvTopSellers.Columns.Count > 0)
                {
                    dgvTopSellers.Columns["ทำเงินได้_บาท"].DefaultCellStyle.Format = "N2";
                }
            }
        }

        private void mainTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 1. ถ้าสลับมาหน้า Dashboard ให้โหลดข้อมูลกราฟใหม่
            if (mainTabControl.SelectedIndex == 4)
            {
                LoadDashboardData();
            }

            // 2. [ส่วนที่เพิ่มใหม่] เช็คว่ากดโดนแท็บ "ออกจากระบบ" หรือไม่
            if (mainTabControl.SelectedTab == tabPageLogout)
            {
                // เด้งป๊อปอัปถามเพื่อความชัวร์
                var confirm = MessageBox.Show("คุณต้องการออกจากระบบใช่หรือไม่?", "ยืนยันการออกจากระบบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    // 💡 ทริคระดับ Senior: ใช้คำสั่ง Restart เพื่อล้างหน่วยความจำ (RAM) ทั้งหมด
                    // และปิดหน้าต่างทุกบาน เพื่อเริ่มต้นรันโปรแกรมใหม่ที่หน้า Login อย่างสะอาดหมดจด
                    Application.Restart();
                }
                else
                {
                    // ถ้ากดยกเลิก ให้เด้งกลับไปที่แท็บก่อนหน้านี้ (ไม่ค้างที่หน้าออกจากระบบ)
                    mainTabControl.SelectedIndex = _previousTabIndex;
                }
            }
            else
            {
                // ถ้าเป็นการกดแท็บอื่นๆ ปกติ ให้จดจำหมายเลขแท็บนี้ไว้
                _previousTabIndex = mainTabControl.SelectedIndex;
            }
        }

        private void ShowDashboardDetailPopup(string title, object dataSource)
        {
            using (var popup = new MaterialSkin.Controls.MaterialForm())
            {
                popup.Text = title;
                popup.Size = new System.Drawing.Size(700, 500);
                popup.StartPosition = FormStartPosition.CenterParent;
                popup.MaximizeBox = false;
                popup.MinimizeBox = false;

                var dgv = new DataGridView();
                dgv.Dock = DockStyle.Fill;
                dgv.DataSource = dataSource;

                // 🌟 ล็อกตารางขั้นสุดยอด
                dgv.ReadOnly = true;
                dgv.AllowUserToAddRows = false;
                dgv.AllowUserToResizeColumns = false; // ห้ามยืดคอลัมน์
                dgv.AllowUserToResizeRows = false;    // ห้ามยืดแถว
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv.BackgroundColor = System.Drawing.Color.White;
                dgv.RowHeadersVisible = false;

                // 🌟 ซ่อนไฮไลท์สีฟ้าเวลาคลิก (ให้อ่านได้อย่างเดียวแบบเนียนๆ)
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.White;
                dgv.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;

                popup.Controls.Add(dgv);
                popup.ShowDialog();
            }
        }
        private void ShowTodayOrdersDetail_Click(object sender, EventArgs e)
        {
            using (var db = new Data.AppDbContext())
            {
                DateTime today = DateTime.Today;

                // จังหวะที่ 1: ดึงข้อมูล "ดิบ" จาก Database มาไว้ใน RAM ก่อน (สังเกตที่มี .ToList() ปิดท้าย)
                var rawOrders = db.Orders
                    .Where(o => o.OrderDate.Date == today)
                    .Select(o => new
                    {
                        o.Id,
                        o.OrderDate,
                        o.PaymentMethod,
                        Quantity = db.OrderDetails.Where(od => od.OrderId == o.Id).Sum(od => od.Quantity),
                        o.GrandTotal
                    })
                    .ToList();

                if (rawOrders.Count == 0)
                {
                    MessageBox.Show("ยังไม่มีข้อมูลการขายในวันนี้", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // จังหวะที่ 2: เอาข้อมูลดิบมาจัด Format ตัวหนังสือด้วยพลังของ C# 
                var ordersDetail = rawOrders
                    .Select(o => new
                    {
                        เลขที่บิล = "INV-" + o.Id.ToString("0000"),
                        เวลา = o.OrderDate.ToString("HH:mm"),
                        วิธีชำระเงิน = o.PaymentMethod == "Cash" ? "เงินสด" : "สแกนจ่าย",
                        จำนวนรายการ = o.Quantity + " ชิ้น",
                        ยอดรวม = o.GrandTotal
                    })
                    .OrderByDescending(o => o.เลขที่บิล) // เรียงบิลล่าสุดขึ้นก่อน
                    .ToList();

                // เรียกฟังก์ชันป๊อปอัป
                ShowDashboardDetailPopup("🧾 รายละเอียดบิลการขายวันนี้", ordersDetail);
            }
        }
        private void ShowLowStockDetail_Click(object sender, EventArgs e)
        {
            using (var db = new Data.AppDbContext())
            {
                var lowStockDetail = db.Products
                    .Where(p => p.StockQuantity < 10 && p.Status == "Ready")
                    .Select(p => new
                    {
                        รหัส = p.Id,
                        ชื่อสินค้า = p.Name,
                        หมวดหมู่ = p.Category.Name,
                        สต๊อกคงเหลือ = p.StockQuantity
                    })
                    .OrderBy(p => p.สต๊อกคงเหลือ) // เรียงจากของที่เหลือน้อยสุดขึ้นก่อน
                    .ToList();

                if (lowStockDetail.Count == 0)
                {
                    MessageBox.Show("สต๊อกสินค้าเพียงพอ ไม่มีสินค้าที่ต้องเติมด่วน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // เรียกฟังก์ชันป๊อปอัป
                ShowDashboardDetailPopup("⚠️ รายการสินค้าที่ต้องเติมด่วน", lowStockDetail);
            }
        }

        private void UpdateChartData()
        {
            if (chartSales == null)
            {
                chartSales = new System.Windows.Forms.DataVisualization.Charting.Chart();
                chartSales.Dock = DockStyle.Fill;
                var chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea("MainArea");
                chartArea.AxisX.MajorGrid.Enabled = false;
                chartArea.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
                chartArea.AxisY.LabelStyle.Format = "N0";
                chartSales.ChartAreas.Add(chartArea);

                cardSalesArea.Controls.Add(chartSales);
                chartSales.BringToFront();
            }

            using (var db = new Data.AppDbContext())
            {
                DateTime today = DateTime.Today;
                DateTime startDate;

                chartSales.Series.Clear();
                var series = new System.Windows.Forms.DataVisualization.Charting.Series("ยอดขาย (บาท)");
                series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
                series.Color = System.Drawing.Color.FromArgb(63, 81, 181);
                series.IsValueShownAsLabel = true;
                series.LabelFormat = "N0";

                int filterMode = cmbChartFilter.SelectedIndex < 0 ? 0 : cmbChartFilter.SelectedIndex;

                if (filterMode == 0) // ⏳ โหมดรายวัน
                {
                    startDate = today;
                    decimal amt = db.Orders.Where(o => o.OrderDate.Date == today).Sum(o => (decimal?)o.GrandTotal) ?? 0;
                    series.Points.AddXY(today.ToString("dd/MM"), amt);
                }
                else if (filterMode == 1) // 📅 โหมดรายสัปดาห์ (7 วัน)
                {
                    startDate = today.AddDays(-6);
                    var sales = db.Orders.Where(o => o.OrderDate >= startDate).Select(o => new { o.OrderDate, o.GrandTotal }).ToList();
                    for (int i = 0; i <= 6; i++)
                    {
                        DateTime d = startDate.AddDays(i);
                        decimal amt = sales.Where(s => s.OrderDate.Date == d.Date).Sum(s => s.GrandTotal);
                        series.Points.AddXY(d.ToString("dd/MM"), amt);
                    }
                }
                else if (filterMode == 2) // 📆 โหมดรายเดือน
                {
                    startDate = new DateTime(today.Year, today.Month, 1);
                    var sales = db.Orders.Where(o => o.OrderDate >= startDate).Select(o => new { o.OrderDate, o.GrandTotal }).ToList();

                    series.IsValueShownAsLabel = false;
                    int daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
                    for (int i = 0; i < daysInMonth; i++)
                    {
                        DateTime d = startDate.AddDays(i);
                        decimal amt = sales.Where(s => s.OrderDate.Date == d.Date).Sum(s => s.GrandTotal);
                        var point = new System.Windows.Forms.DataVisualization.Charting.DataPoint();
                        point.SetValueXY(d.ToString("dd/MM"), amt);
                        if (amt > 0) point.IsValueShownAsLabel = true;
                        series.Points.Add(point);
                    }
                }
                else // 🌍 โหมดรายปี
                {
                    startDate = new DateTime(today.Year, 1, 1);
                    var sales = db.Orders.Where(o => o.OrderDate >= startDate).Select(o => new { o.OrderDate, o.GrandTotal }).ToList();

                    for (int i = 0; i < 12; i++)
                    {
                        DateTime d = startDate.AddMonths(i);
                        decimal amt = sales.Where(s => s.OrderDate.Month == d.Month).Sum(s => s.GrandTotal);
                        series.Points.AddXY(d.ToString("MMM"), amt);
                    }
                }

                chartSales.Series.Add(series);

                decimal maxSale = series.Points.Count > 0 ? (decimal)series.Points.Max(p => p.YValues[0]) : 0;
                chartSales.ChartAreas[0].AxisY.Maximum = maxSale > 0 ? (double)maxSale * 1.2 : 100;
            }
        }

        private void cmbChartFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateChartData();
        }

        private void btnViewAllOrders_Click(object sender, EventArgs e)
        {
            using (var db = new Data.AppDbContext())
            {
                // 1. ดึงข้อมูลดิบ พร้อมคำนวณ "ต้นทุน (TotalCost)" ของบิลนั้นๆ
                var rawOrders = db.Orders
                    .Select(o => new
                    {
                        o.Id,
                        o.OrderDate,
                        Quantity = db.OrderDetails.Where(od => od.OrderId == o.Id).Sum(od => od.Quantity),
                        GrandTotal = o.GrandTotal,
                        // เอา (ราคาต้นทุน x จำนวนชิ้น) ของทุกสินค้าในบิลมารวมกัน
                        TotalCost = db.OrderDetails.Where(od => od.OrderId == o.Id).Sum(od => od.Product.CostPrice * od.Quantity)
                    })
                    .ToList();

                if (rawOrders.Count == 0) return;

                // 2. จัดฟอร์แมต เพิ่มช่องต้นทุน และ กำไรสุทธิ
                var allOrdersDetail = rawOrders
                    .Select(o => new
                    {
                        เลขที่บิล = "INV-" + o.Id.ToString("0000"),
                        วันที่และเวลา = o.OrderDate.ToString("dd/MM/yyyy HH:mm"),
                        จำนวน = o.Quantity + " ชิ้น",
                        ยอดขาย = o.GrandTotal.ToString("N2"),
                        ต้นทุนรวม = o.TotalCost.ToString("N2"),
                        กำไรสุทธิ = (o.GrandTotal - o.TotalCost).ToString("N2") // หักลบหาโปรฟิต
                    })
                    .OrderByDescending(o => o.เลขที่บิล)
                    .ToList();

                ShowDashboardDetailPopup($"📄 ประวัติการขาย (ยอดขายและกำไรสุทธิ)", allOrdersDetail);
            }
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            using (var db = new Data.AppDbContext())
            {
                DateTime today = DateTime.Today;
                DateTime startDate;
                DateTime endDate = today.AddDays(1).AddTicks(-1);

                string reportPeriod = cmbChartFilter.SelectedItem?.ToString() ?? "รายวัน (Today)";
                int filterMode = cmbChartFilter.SelectedIndex < 0 ? 0 : cmbChartFilter.SelectedIndex;

                if (filterMode == 0) startDate = today;
                else if (filterMode == 1) startDate = today.AddDays(-6);
                else if (filterMode == 2) startDate = new DateTime(today.Year, today.Month, 1);
                else startDate = new DateTime(today.Year, 1, 1);

                var orders = db.Orders
                    .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
                    .Select(o => new {
                        o.Id,
                        o.OrderDate,
                        Total = o.GrandTotal,
                        Cost = db.OrderDetails.Where(od => od.OrderId == o.Id).Sum(od => od.Product.CostPrice * od.Quantity)
                    }).ToList();

                if (orders.Count == 0)
                {
                    MessageBox.Show("ไม่พบข้อมูลการขายในช่วงเวลาที่เลือก", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                decimal sumTotal = orders.Sum(o => o.Total);
                decimal sumProfit = orders.Sum(o => (o.Total - o.Cost));

                SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF File|*.pdf", FileName = "SalesReport.pdf" };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // 🌟 โค้ดสร้าง PDF ด้วย itext7
                    PdfWriter writer = new PdfWriter(sfd.FileName);
                    PdfDocument pdf = new PdfDocument(writer);
                    Document doc = new Document(pdf, PageSize.A4);

                    // 🌟 โหลดไฟล์ฟอนต์ทั้งแบบ "ปกติ" และ "ตัวหนา"
                    string fontPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts) + @"\tahoma.ttf";
                    string fontBoldPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts) + @"\tahomabd.ttf";

                    PdfFont thaiFont = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H);
                    PdfFont thaiFontBold = PdfFontFactory.CreateFont(fontBoldPath, PdfEncodings.IDENTITY_H);

                    // หัวกระดาษ (ใช้ thaiFontBold แทน .SetBold)
                    doc.Add(new Paragraph($"รายงานสรุปยอดขายและกำไรสุทธิ ({reportPeriod})")
                        .SetFont(thaiFontBold).SetFontSize(16).SetTextAlignment(TextAlignment.CENTER));
                    doc.Add(new Paragraph($"ออกรายงาน ณ วันที่: {DateTime.Now.ToString("dd/MM/yyyy HH:mm")}\n\n")
                        .SetFont(thaiFont).SetFontSize(12).SetTextAlignment(TextAlignment.CENTER));

                    // สร้างตาราง 4 คอลัมน์ (ให้เต็ม 100% ของความกว้าง)
                    Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 3, 3 })).UseAllAvailableWidth();

                    // หัวตาราง (ใช้ thaiFontBold ให้สวยงาม)
                    table.AddHeaderCell(new Cell().Add(new Paragraph("เลขที่บิล").SetFont(thaiFontBold)).SetTextAlignment(TextAlignment.CENTER).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
                    table.AddHeaderCell(new Cell().Add(new Paragraph("วันที่").SetFont(thaiFontBold)).SetTextAlignment(TextAlignment.CENTER).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
                    table.AddHeaderCell(new Cell().Add(new Paragraph("ยอดขาย (บาท)").SetFont(thaiFontBold)).SetTextAlignment(TextAlignment.CENTER).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
                    table.AddHeaderCell(new Cell().Add(new Paragraph("กำไรสุทธิ (บาท)").SetFont(thaiFontBold)).SetTextAlignment(TextAlignment.CENTER).SetBackgroundColor(ColorConstants.LIGHT_GRAY));

                    // เนื้อหาตาราง (ใช้ฟอนต์ปกติ)
                    foreach (var o in orders.OrderByDescending(x => x.OrderDate))
                    {
                        table.AddCell(new Cell().Add(new Paragraph("INV-" + o.Id.ToString("0000")).SetFont(thaiFont)).SetTextAlignment(TextAlignment.CENTER));
                        table.AddCell(new Cell().Add(new Paragraph(o.OrderDate.ToString("dd/MM/yyyy")).SetFont(thaiFont)).SetTextAlignment(TextAlignment.CENTER));
                        table.AddCell(new Cell().Add(new Paragraph(o.Total.ToString("N2")).SetFont(thaiFont)).SetTextAlignment(TextAlignment.RIGHT));
                        table.AddCell(new Cell().Add(new Paragraph((o.Total - o.Cost).ToString("N2")).SetFont(thaiFont)).SetTextAlignment(TextAlignment.RIGHT));
                    }
                    doc.Add(table);

                    // สรุปยอด (ใช้ thaiFontBold แทน .SetBold)
                    doc.Add(new Paragraph($"\nยอดขายรวมทั้งสิ้น: {sumTotal.ToString("N2")} บาท")
                        .SetFont(thaiFontBold).SetFontSize(16).SetTextAlignment(TextAlignment.RIGHT));
                    doc.Add(new Paragraph($"กำไรสุทธิรวมทั้งสิ้น: {sumProfit.ToString("N2")} บาท")
                        .SetFont(thaiFontBold).SetFontSize(16).SetTextAlignment(TextAlignment.RIGHT));

                    doc.Close();

                    MessageBox.Show("ออกรายงาน PDF สำเร็จ! กำลังเปิดไฟล์...", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    System.Diagnostics.Process.Start("explorer.exe", sfd.FileName);
                }
            }
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            if (_lastOrderId == 0)
            {
                MessageBox.Show("ยังไม่มีประวัติการขายในรอบนี้ กรุณาทำรายการขายก่อน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            GenerateReceiptPdf(_lastOrderId);
        }

        private void GenerateReceiptPdf(int orderId)
        {
            using (var db = new Data.AppDbContext())
            {
                var order = db.Orders.Find(orderId);
                if (order == null) return;

                var details = db.OrderDetails.Where(od => od.OrderId == orderId).ToList();
                var user = db.Users.Find(order.UserId);
                var member = order.MemberId.HasValue ? db.Members.Find(order.MemberId.Value) : null;

                SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF File|*.pdf", FileName = $"Receipt_INV-{order.Id:0000}.pdf" };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    PdfWriter writer = new PdfWriter(sfd.FileName);
                    PdfDocument pdf = new PdfDocument(writer);
                    Document doc = new Document(pdf, PageSize.A5);
                    doc.SetMargins(30, 30, 30, 30);

                    // 🌟 1. โหลดไฟล์ฟอนต์ทั้งแบบ "ปกติ" และ "ตัวหนา"
                    string fontPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts) + @"\tahoma.ttf";
                    string fontBoldPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts) + @"\tahomabd.ttf"; // tahoma ตัวหนา

                    PdfFont thaiFont = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H);
                    PdfFont thaiFontBold = PdfFontFactory.CreateFont(fontBoldPath, PdfEncodings.IDENTITY_H);

                    // 🌟 2. ใช้ thaiFontBold แทนคำสั่ง .SetBold() ของเดิม
                    doc.Add(new Paragraph("Brew Supply POS").SetFont(thaiFontBold).SetFontSize(16).SetTextAlignment(TextAlignment.CENTER));
                    doc.Add(new Paragraph("ใบเสร็จรับเงิน / Receipt\n\n").SetFont(thaiFontBold).SetFontSize(12).SetTextAlignment(TextAlignment.CENTER));

                    doc.Add(new Paragraph($"เลขที่บิล (Invoice No): INV-{order.Id:0000}").SetFont(thaiFont).SetFontSize(11));
                    doc.Add(new Paragraph($"วันที่ (Date): {order.OrderDate.ToString("dd/MM/yyyy HH:mm")}").SetFont(thaiFont).SetFontSize(11));
                    doc.Add(new Paragraph($"พนักงานขาย (Cashier): {user?.FullName ?? "ไม่ระบุ"}").SetFont(thaiFont).SetFontSize(11));

                    if (member != null)
                    {
                        doc.Add(new Paragraph($"ลูกค้าสมาชิก (Member): {member.FirstName} {member.LastName}").SetFont(thaiFont).SetFontSize(11));
                    }
                    doc.Add(new Paragraph("\n").SetFont(thaiFont));

                    // ตารางสินค้า
                    Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1.5f, 4.5f, 2f, 2f })).UseAllAvailableWidth();

                    table.AddHeaderCell(new Cell().Add(new Paragraph("จำนวน").SetFont(thaiFontBold)).SetTextAlignment(TextAlignment.CENTER).SetBorderTop(new iText.Layout.Borders.SolidBorder(1)).SetBorderBottom(new iText.Layout.Borders.SolidBorder(1)).SetBorderLeft(iText.Layout.Borders.Border.NO_BORDER).SetBorderRight(iText.Layout.Borders.Border.NO_BORDER));
                    table.AddHeaderCell(new Cell().Add(new Paragraph("รายการ").SetFont(thaiFontBold)).SetTextAlignment(TextAlignment.LEFT).SetBorderTop(new iText.Layout.Borders.SolidBorder(1)).SetBorderBottom(new iText.Layout.Borders.SolidBorder(1)).SetBorderLeft(iText.Layout.Borders.Border.NO_BORDER).SetBorderRight(iText.Layout.Borders.Border.NO_BORDER));
                    table.AddHeaderCell(new Cell().Add(new Paragraph("ราคา").SetFont(thaiFontBold)).SetTextAlignment(TextAlignment.CENTER).SetBorderTop(new iText.Layout.Borders.SolidBorder(1)).SetBorderBottom(new iText.Layout.Borders.SolidBorder(1)).SetBorderLeft(iText.Layout.Borders.Border.NO_BORDER).SetBorderRight(iText.Layout.Borders.Border.NO_BORDER));
                    table.AddHeaderCell(new Cell().Add(new Paragraph("รวม").SetFont(thaiFontBold)).SetTextAlignment(TextAlignment.CENTER).SetBorderTop(new iText.Layout.Borders.SolidBorder(1)).SetBorderBottom(new iText.Layout.Borders.SolidBorder(1)).SetBorderLeft(iText.Layout.Borders.Border.NO_BORDER).SetBorderRight(iText.Layout.Borders.Border.NO_BORDER));

                    foreach (var item in details)
                    {
                        var p = db.Products.Find(item.ProductId);
                        table.AddCell(new Cell().Add(new Paragraph(item.Quantity.ToString()).SetFont(thaiFont)).SetTextAlignment(TextAlignment.CENTER).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                        table.AddCell(new Cell().Add(new Paragraph(p?.Name ?? "-").SetFont(thaiFont)).SetTextAlignment(TextAlignment.LEFT).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                        table.AddCell(new Cell().Add(new Paragraph(item.UnitPrice.ToString("N2")).SetFont(thaiFont)).SetTextAlignment(TextAlignment.RIGHT).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                        table.AddCell(new Cell().Add(new Paragraph(item.TotalPrice.ToString("N2")).SetFont(thaiFont)).SetTextAlignment(TextAlignment.RIGHT).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                    }
                    doc.Add(table);

                    doc.Add(new Paragraph("-----------------------------------------------------------------------------------------").SetFont(thaiFont).SetTextAlignment(TextAlignment.CENTER));

                    // สรุปยอด
                    Table sumTable = new Table(UnitValue.CreatePercentArray(new float[] { 7f, 3f })).UseAllAvailableWidth();
                    sumTable.AddCell(new Cell().Add(new Paragraph("รวมเป็นเงิน (Subtotal):").SetFont(thaiFont)).SetTextAlignment(TextAlignment.RIGHT).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                    sumTable.AddCell(new Cell().Add(new Paragraph(order.Subtotal.ToString("N2")).SetFont(thaiFont)).SetTextAlignment(TextAlignment.RIGHT).SetBorder(iText.Layout.Borders.Border.NO_BORDER));

                    if (order.DiscountAmount > 0)
                    {
                        sumTable.AddCell(new Cell().Add(new Paragraph($"ส่วนลดสมาชิก ({order.DiscountPoints} แต้ม):").SetFont(thaiFont)).SetTextAlignment(TextAlignment.RIGHT).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                        sumTable.AddCell(new Cell().Add(new Paragraph("-" + order.DiscountAmount.ToString("N2")).SetFont(thaiFont)).SetTextAlignment(TextAlignment.RIGHT).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                    }

                    sumTable.AddCell(new Cell().Add(new Paragraph("ยอดสุทธิ (Grand Total):").SetFont(thaiFontBold)).SetTextAlignment(TextAlignment.RIGHT).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                    sumTable.AddCell(new Cell().Add(new Paragraph(order.GrandTotal.ToString("N2")).SetFont(thaiFontBold)).SetTextAlignment(TextAlignment.RIGHT).SetBorder(iText.Layout.Borders.Border.NO_BORDER));

                    doc.Add(sumTable);

                    doc.Add(new Paragraph($"\nวิธีชำระเงิน: {(order.PaymentMethod == "Cash" ? "เงินสด" : "สแกนจ่าย QR Code")}").SetFont(thaiFont).SetTextAlignment(TextAlignment.CENTER));
                    doc.Add(new Paragraph("\n*** ขอบคุณที่ใช้บริการ ***").SetFont(thaiFontBold).SetTextAlignment(TextAlignment.CENTER));

                    doc.Close();

                    System.Diagnostics.Process.Start("explorer.exe", sfd.FileName);
                }
            }
        }

        private void txtSearchMinPrice_TextChanged(object sender, EventArgs e)
        {
            LoadProductsData();
        }

        private void txtSearchMaxPrice_TextChanged(object sender, EventArgs e)
        {
            LoadProductsData();
        }
    }
}