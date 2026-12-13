# ☕ CafePOS Project (Desktop Point of Sale System)

ระบบขายหน้าร้าน (POS) และจัดการสินค้าคงคลังสำหรับร้านกาแฟ/ชา พัฒนาด้วย **C# Windows Forms (.NET 10)** และเชื่อมต่อฐานข้อมูล **SQL Server** ผ่าน **Entity Framework Core**

## ผู้จัดทำ
* **ชื่อ-นามสกุล:** นายภากร อำไพกุล (Phakorn Umpaikul)
* **รหัสนักศึกษา:** 6704022611050

---

## ฟีเจอร์หลัก (Key Features)
* **ระบบจัดการผู้ใช้งาน (Authentication):** หน้าเข้าสู่ระบบ (`LoginForm`) และสมัครสมาชิก (`RegisterForm`)
* **ระบบขายหน้าร้าน (POS & Checkout):** จัดการตะกร้าสินค้า คำนวณยอด และชำระเงิน (`MainForm`, `CheckoutForm`)
* **การจัดการข้อมูล (Database & Models):** รองรับข้อมูลหมวดหมู่สินค้า (`Category`), สินค้า (`Product`), สมาชิก (`Member`), คำสั่งซื้อ (`Order`, `OrderDetail`), และผู้ใช้งาน (`User`)
* **การแสดงผลและสร้างเอกสาร (UI & Utilities):**
  * ตกแต่งหน้าจอด้วย **MaterialSkin**
  * รองรับการแสดงผลกราฟสรุปข้อมูล (`System.Windows.Forms.DataVisualization`)
  * รองรับการสร้าง **QR Code** ด้วย `QRCoder`
  * รองรับการส่งออกเอกสาร PDF ด้วย `iText`

---

## เทคโนโลยีที่ใช้ (Tech Stack)
* **Framework:** .NET 10.0 (`net10.0-windows`) / Windows Forms
* **Database:** Microsoft SQL Server
* **ORM:** Entity Framework Core (`Microsoft.EntityFrameworkCore.SqlServer`)
* **Libraries:** MaterialSkin, QRCoder, iText, DataVisualization

---

## โครงสร้างโปรเจกต์ (Project Structure)
```text
CafePOS_Project/
├── CafePOS_Project/
│   ├── Data/
│   │   └── AppDbContext.cs         # จัดการการเชื่อมต่อฐานข้อมูล EF Core
│   ├── Forms/
│   │   ├── LoginForm.cs            # หน้าเข้าสู่ระบบ
│   │   ├── RegisterForm.cs         # หน้าสมัครสมาชิก
│   │   ├── MainForm.cs             # หน้าหลักและระบบขาย POS
│   │   └── CheckoutForm.cs         # หน้าชำระเงิน
│   ├── Migrations/                 # ประวัติการสร้างและอัปเดตฐานข้อมูล
│   ├── Models/                     # คลาสข้อมูล (Category, Member, Order, OrderDetail, Product, User)
│   ├── Properties/                 # การตั้งค่าและ Resources ของโปรเจกต์
│   ├── Resources/                  # รูปภาพและไอคอนที่ใช้ในระบบ
│   ├── CafePOS_Project.csproj
│   └── Program.cs
└── CafePOS_Project.slnx

---

## 🚀 วิธีการติดตั้งและใช้งาน (Getting Started)
1. Clone หรือดาวน์โหลดโปรเจกต์นี้ลงเครื่อง
2. เปิดไฟล์ **`CafePOS_Project.slnx`** ด้วย **Visual Studio** (รองรับ .NET 10)
3. ตรวจสอบและแก้ไข Connection String ในไฟล์ `Data/AppDbContext.cs` ให้ตรงกับ SQL Server ในเครื่องของคุณ
4. เปิด Package Manager Console ใน Visual Studio แล้วรันคำสั่งเพื่อสร้างฐานข้อมูล:
   ```powershell
   Update-Database
   ```
5. กด **Start (F5)** เพื่อเริ่มใช้งานระบบ