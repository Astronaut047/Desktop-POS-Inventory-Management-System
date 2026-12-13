using Microsoft.EntityFrameworkCore;
using CafePOS_Project.Models; // อย่าลืม using Models เข้ามาด้วยนะครับ

namespace CafePOS_Project.Data
{
    public class AppDbContext : DbContext
    {
        // สร้าง DbSet ซึ่งจะเป็นตัวแทนของ "ตาราง" ในฐานข้อมูล
        public DbSet<User> Users { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        // กำหนดการเชื่อมต่อฐานข้อมูล (Connection String)
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // ใช้ LocalDB ซึ่งมีติดมากับ Visual Studio เหมาะกับโปรเจกต์นักศึกษามากที่สุดครับ
            optionsBuilder.UseSqlServer(@"Server=AsTolFo;Database=CafePOSDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        // จัดการเงื่อนไขพิเศษ (Fluent API)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🌟 ตอบโจทย์ Requirement 1.5: ป้องกันการลบสินค้าที่เคยถูกขายไปแล้ว
            // โดยการปิด Cascade Delete ป้องกันไม่ให้เผลอลบสินค้าแล้วบิลเก่าๆ หายไปด้วย
            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(od => od.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}