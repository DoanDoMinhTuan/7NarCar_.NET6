using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace WebNews.Models
{
    public partial class Data_TinTuc_MobifoneContext : DbContext
    {
        public Data_TinTuc_MobifoneContext()
        {
        }

        public Data_TinTuc_MobifoneContext(DbContextOptions<Data_TinTuc_MobifoneContext> options)
            : base(options)
        {
        }

        public virtual DbSet<BaiViet> BaiViets { get; set; } = null!;
        public virtual DbSet<BinhLuan> BinhLuans { get; set; } = null!;
        public virtual DbSet<ChuDe> ChuDes { get; set; } = null!;
        public virtual DbSet<DanhMuc> DanhMucs { get; set; } = null!;
        public virtual DbSet<LuotThich> LuotThiches { get; set; } = null!;
        public virtual DbSet<NguoiDung> NguoiDungs { get; set; } = null!;
        public virtual DbSet<Quyen> Quyens { get; set; } = null!;
        public virtual DbSet<ViPham> ViPhams { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Data Source=PHANDINH\\SQLEXPRESS;Initial Catalog=Data_TinTuc_Mobifone;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BaiViet>(entity =>
            {
                entity.HasKey(e => e.MaBaiViet)
                    .HasName("PK__BaiViet__AEDD5647D28A0751");

                entity.ToTable("BaiViet");

                entity.Property(e => e.BinhLuan).HasDefaultValueSql("((0))");

                entity.Property(e => e.LuotThich).HasDefaultValueSql("((0))");

                entity.Property(e => e.LuotXem).HasDefaultValueSql("((0))");

                entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");

                entity.Property(e => e.NgayDang)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TaiKhoan)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.TenBaiViet).HasMaxLength(200);

                entity.Property(e => e.TrangThai).HasDefaultValueSql("((0))");

                entity.HasOne(d => d.MaChuDeNavigation)
                    .WithMany(p => p.BaiViets)
                    .HasForeignKey(d => d.MaChuDe)
                    .HasConstraintName("FK__BaiViet__MaChuDe__2B3F6F97");

                entity.HasOne(d => d.TaiKhoanNavigation)
                    .WithMany(p => p.BaiViets)
                    .HasForeignKey(d => d.TaiKhoan)
                    .HasConstraintName("FK__BaiViet__TaiKhoa__2C3393D0");
            });

            modelBuilder.Entity<BinhLuan>(entity =>
            {
                entity.HasKey(e => e.MaBinhLuan)
                    .HasName("PK__BinhLuan__87CB66A0349F96B6");

                entity.ToTable("BinhLuan");

                entity.Property(e => e.NgayBinhLuan)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TaiKhoan)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.MaBaiVietNavigation)
                    .WithMany(p => p.BinhLuans)
                    .HasForeignKey(d => d.MaBaiViet)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK__BinhLuan__MaBaiV__300424B4");

                entity.HasOne(d => d.TaiKhoanNavigation)
                    .WithMany(p => p.BinhLuans)
                    .HasForeignKey(d => d.TaiKhoan)
                    .HasConstraintName("FK__BinhLuan__TaiKho__30F848ED");
            });

            modelBuilder.Entity<ChuDe>(entity =>
            {
                entity.HasKey(e => e.MaChuDe)
                    .HasName("PK__ChuDe__358545115495D964");

                entity.ToTable("ChuDe");

                entity.Property(e => e.HienThi).HasDefaultValueSql("((0))");

                entity.Property(e => e.LuotXem).HasDefaultValueSql("((0))");

                entity.Property(e => e.SoBaiViet).HasDefaultValueSql("((0))");

                entity.Property(e => e.TenChuDe).HasMaxLength(100);

                entity.HasOne(d => d.MaDanhMucNavigation)
                    .WithMany(p => p.ChuDes)
                    .HasForeignKey(d => d.MaDanhMuc)
                    .HasConstraintName("FK__ChuDe__MaDanhMuc__173876EA");
            });

            modelBuilder.Entity<DanhMuc>(entity =>
            {
                entity.HasKey(e => e.MaDanhMuc)
                    .HasName("PK__DanhMuc__B37508872BA4AC92");

                entity.ToTable("DanhMuc");

                entity.Property(e => e.HienThi).HasDefaultValueSql("((1))");

                entity.Property(e => e.SoChuDe).HasDefaultValueSql("((0))");

                entity.Property(e => e.TenDanhMuc).HasMaxLength(100);
            });

            modelBuilder.Entity<LuotThich>(entity =>
            {
                entity.HasKey(e => new { e.MaBaiViet, e.TaiKhoan })
                    .HasName("PK__LuotThic__A386DA3817DD2C7C");

                entity.ToTable("LuotThich");

                entity.Property(e => e.TaiKhoan)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.NgayThich)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.MaBaiVietNavigation)
                    .WithMany(p => p.LuotThiches)
                    .HasForeignKey(d => d.MaBaiViet)
                    .HasConstraintName("FK__LuotThich__MaBai__34C8D9D1");

                entity.HasOne(d => d.TaiKhoanNavigation)
                    .WithMany(p => p.LuotThiches)
                    .HasForeignKey(d => d.TaiKhoan)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__LuotThich__TaiKh__35BCFE0A");
            });

            modelBuilder.Entity<NguoiDung>(entity =>
            {
                entity.HasKey(e => e.TaiKhoan)
                    .HasName("PK__NguoiDun__D5B8C7F1C738146C");

                entity.ToTable("NguoiDung");

                entity.Property(e => e.TaiKhoan)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.DiemThanhTich).HasDefaultValueSql("((0))");

                entity.Property(e => e.GioiTinh).HasDefaultValueSql("((0))");

                entity.Property(e => e.HinhAnh)
                    .HasMaxLength(200)
                    .HasDefaultValueSql("(N'AnhMacDinh.png')");

                entity.Property(e => e.Ho).HasMaxLength(100);

                entity.Property(e => e.MatKhau)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.NgaySinh).HasColumnType("date");

                entity.Property(e => e.SoBaiViet).HasDefaultValueSql("((0))");

                entity.Property(e => e.Ten).HasMaxLength(50);

                entity.Property(e => e.TrangThai).HasDefaultValueSql("((0))");

                entity.HasOne(d => d.MaQuyenNavigation)
                    .WithMany(p => p.NguoiDungs)
                    .HasForeignKey(d => d.MaQuyen)
                    .HasConstraintName("FK__NguoiDung__MaQuy__20C1E124");
            });

            modelBuilder.Entity<Quyen>(entity =>
            {
                entity.HasKey(e => e.MaQuyen)
                    .HasName("PK__Quyen__1D4B7ED4253348ED");

                entity.ToTable("Quyen");

                entity.Property(e => e.TenQuyen).HasMaxLength(100);
            });

            modelBuilder.Entity<ViPham>(entity =>
            {
                entity.HasKey(e => e.MaViPham)
                    .HasName("PK__ViPham__F1921D8978314B22");

                entity.ToTable("ViPham");

                entity.Property(e => e.NoiDungViPham).HasMaxLength(100);

                entity.Property(e => e.TaiKhoan)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.TaiKhoanNavigation)
                    .WithMany(p => p.ViPhams)
                    .HasForeignKey(d => d.TaiKhoan)
                    .HasConstraintName("FK__ViPham__TaiKhoan__239E4DCF");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
