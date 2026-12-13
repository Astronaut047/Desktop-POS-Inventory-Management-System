using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;
using QRCoder;

namespace CafePOS_Project.Forms
{
    public partial class CheckoutForm : MaterialForm
    {
        private decimal _subTotal = 0;      // ยอดก่อนหักส่วนลด
        private decimal _grandTotal = 0;    // ยอดหลังหักส่วนลด
        private int _maxPoints = 0;         // แต้มสูงสุดที่ลูกค้ามี

        // 🌟 ตัวแปร 3 ตัวนี้จะส่งกลับไปให้ MainForm บันทึกลง Database
        public int UsedPoints { get; private set; } = 0;
        public decimal DiscountAmount { get; private set; } = 0;
        public decimal FinalGrandTotal => _grandTotal;
        public string SelectedPaymentMethod { get; private set; }

        private readonly string _storePromptPay = "0960315174";

        // 🌟 อัปเกรด Constructor ให้รับค่า แต้มของสมาชิก (memberPoints) เข้ามาด้วย
        public CheckoutForm(decimal totalAmount, int memberPoints = 0)
        {
            InitializeComponent();

            _subTotal = totalAmount;
            _grandTotal = totalAmount;
            _maxPoints = memberPoints;

            lblTotalAmount.Text = $"ยอดที่ต้องชำระ: {_grandTotal.ToString("N2")} บาท";
            lblMemberPoints.Text = $"แต้มสะสมของลูกค้า: {_maxPoints} แต้ม";

            // ถ้าไม่มีแต้ม หรือไม่ได้เลือกลูกค้าสมาชิก ให้ซ่อนช่องใส่แต้มไปเลย
            if (_maxPoints <= 0)
            {
                txtUsePoints.Visible = false;
                btnApplyPoints.Visible = false;
                lblMemberPoints.Visible = false;
                lblDiscount.Visible = false;
            }

            InitializeUI();
        }

        private void InitializeUI()
        {
            txtReceive.Visible = false;
            lblChange.Visible = false;
            picQR.Visible = false;
            btnConfirm.Enabled = false;
        }

        // 🌟 เพิ่มฟังก์ชันปุ่ม "ใช้ส่วนลด"
        private void btnApplyPoints_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtUsePoints.Text, out int pointsToUse))
            {
                if (pointsToUse > _maxPoints)
                {
                    MessageBox.Show("ลูกค้ามีแต้มไม่พอ!", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (pointsToUse < 0) return;

                // กฎ: 10 แต้ม = 1 บาท
                decimal calculateDiscount = pointsToUse / 10m;

                // ป้องกันไม่ให้ส่วนลดมากกว่าราคาสินค้า
                if (calculateDiscount > _subTotal)
                {
                    calculateDiscount = _subTotal;
                    pointsToUse = (int)(calculateDiscount * 10); // ปรับแต้มที่ใช้ให้พอดีกับราคาสินค้า
                    txtUsePoints.Text = pointsToUse.ToString();
                }

                // อัปเดตตัวแปรเตรียมส่งกลับ
                UsedPoints = pointsToUse;
                DiscountAmount = calculateDiscount;
                _grandTotal = _subTotal - DiscountAmount;

                // อัปเดตหน้าจอ
                lblDiscount.Text = $"ส่วนลด (ใช้ {UsedPoints} แต้ม): -{DiscountAmount.ToString("N2")} บาท";
                lblTotalAmount.Text = $"ยอดสุทธิ: {_grandTotal.ToString("N2")} บาท";

                // คำนวณเงินทอนใหม่ (ถ้าพิมพ์เงินสดรับมาไว้แล้ว)
                CalculateChange();

                MessageBox.Show($"ใช้ส่วนลดสำเร็จ {_grandTotal} บาท", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ==========================================
        // 1. ระบบสลับวิธีชำระเงิน (UI Logic)
        // ==========================================
        private void cmbPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPaymentMethod.SelectedIndex == 0) // เงินสด
            {
                txtReceive.Visible = true;
                lblChange.Visible = true;
                picQR.Visible = false;

                // คำนวณเงินทอนใหม่เพื่อเช็คการปลดล็อคปุ่มยืนยัน
                CalculateChange();
            }
            else if (cmbPaymentMethod.SelectedIndex == 1) // สแกนจ่าย
            {
                txtReceive.Visible = false;
                lblChange.Visible = false;
                picQR.Visible = true;

                GeneratePromptPayQR();

                // สแกนจ่าย อนุญาตให้กดยืนยันได้เลย (พนักงานต้องเช็คสลิปเอง)
                btnConfirm.Enabled = true;
            }
        }

        // ==========================================
        // 2. ระบบคำนวณเงินสด และดักจับความผิดพลาด
        // ==========================================
        private void txtReceive_TextChanged(object sender, EventArgs e)
        {
            CalculateChange();
        }

        private void CalculateChange()
        {
            // ถ้าไม่ใช่โหมดเงินสด ให้ออกจากการคำนวณ
            if (cmbPaymentMethod.SelectedIndex != 0) return;

            if (decimal.TryParse(txtReceive.Text, out decimal receiveAmount))
            {
                decimal change = receiveAmount - _grandTotal;
                if (change >= 0)
                {
                    lblChange.Text = $"เงินทอน: {change.ToString("N2")} บาท";
                    lblChange.ForeColor = Color.Green;
                    btnConfirm.Enabled = true; // เงินพอ ปลดล็อคปุ่มยืนยัน
                }
                else
                {
                    lblChange.Text = $"ยังขาดเงินอีก: {Math.Abs(change).ToString("N2")} บาท";
                    lblChange.ForeColor = Color.Red;
                    btnConfirm.Enabled = false; // เงินไม่พอ ล็อคปุ่มไว้
                }
            }
            else
            {
                lblChange.Text = "กรุณาระบุจำนวนเงินให้ถูกต้อง";
                lblChange.ForeColor = Color.Red;
                btnConfirm.Enabled = false;
            }
        }

        // ==========================================
        // 3. ระบบสร้าง QR Code PromptPay มาตรฐาน EMVCo
        // ==========================================
        private void GeneratePromptPayQR()
        {
            try
            {
                string promptPayPayload = GeneratePromptPayPayload(_storePromptPay, _grandTotal);

                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(promptPayPayload, QRCodeGenerator.ECCLevel.L))
                using (QRCode qrCode = new QRCode(qrCodeData))
                {
                    // Scale ขนาด 6 พิกเซลต่อ 1 บล็อกของ QR
                    picQR.Image = qrCode.GetGraphic(6);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"เกิดข้อผิดพลาดในการสร้าง QR Code: {ex.Message}", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnConfirm.Enabled = false;
            }
        }

        private string GeneratePromptPayPayload(string promptPayID, decimal amount)
        {
            string target = promptPayID;

            // แปลงเบอร์โทร 09x เป็น 00669x ตามมาตรฐาน
            if (target.Length == 10 && target.StartsWith("0"))
            {
                target = "0066" + target.Substring(1);
            }

            string tag29 = "0016A0000006770101110113" + target;
            tag29 = "29" + tag29.Length.ToString("00") + tag29;

            string amountStr = amount.ToString("0.00");
            string tag54 = "54" + amountStr.Length.ToString("00") + amountStr;

            string payload = "000201010212" + tag29 + "5303764" + tag54 + "5802TH6304";

            string crc = CalculateCRC16(payload);
            return payload + crc;
        }

        private string CalculateCRC16(string data)
        {
            int crc = 0xFFFF;
            for (int i = 0; i < data.Length; i++)
            {
                crc ^= data[i] << 8;
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 0x8000) != 0)
                        crc = (crc << 1) ^ 0x1021;
                    else
                        crc <<= 1;
                }
            }
            return (crc & 0xFFFF).ToString("X4");
        }

        // ==========================================
        // 4. การจัดการปุ่ม ยืนยัน / ยกเลิก
        // ==========================================
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // สามารถเพิ่ม Logic การดักจับขั้นสุดท้ายที่นี่ได้
            SelectedPaymentMethod = cmbPaymentMethod.SelectedIndex == 0 ? "Cash" : "PromptPay";
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
