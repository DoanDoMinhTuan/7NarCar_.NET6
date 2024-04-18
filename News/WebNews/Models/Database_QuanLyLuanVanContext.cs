using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace WebNews.Models
{
    public partial class Database_QuanLyLuanVanContext : DbContext
    {
        public Database_QuanLyLuanVanContext()
        {
        }

        public Database_QuanLyLuanVanContext(DbContextOptions<Database_QuanLyLuanVanContext> options)
            : base(options)
        {
        }

        public virtual DbSet<BaoCaoTuan> BaoCaoTuans { get; set; } = null!;
        public virtual DbSet<BaoVeLuanVan> BaoVeLuanVans { get; set; } = null!;
        public virtual DbSet<CanBo> CanBos { get; set; } = null!;
        public virtual DbSet<DeTai> DeTais { get; set; } = null!;
        public virtual DbSet<HoiDong> HoiDongs { get; set; } = null!;
        public virtual DbSet<HuongDan> HuongDans { get; set; } = null!;
        public virtual DbSet<Khoa> Khoas { get; set; } = null!;
        public virtual DbSet<LoaiPhong> LoaiPhongs { get; set; } = null!;
        public virtual DbSet<Lop> Lops { get; set; } = null!;
        public virtual DbSet<Nganh> Nganhs { get; set; } = null!;
        public virtual DbSet<Nhom> Nhoms { get; set; } = null!;
        public virtual DbSet<NhomBaoCaoTuan> NhomBaoCaoTuans { get; set; } = null!;
        public virtual DbSet<Phong> Phongs { get; set; } = null!;
        public virtual DbSet<Quyen> Quyens { get; set; } = null!;
        public virtual DbSet<SinhVien> SinhViens { get; set; } = null!;
        public virtual DbSet<ThamGium> ThamGia { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Data Source=PHANDINH\\SQLEXPRESS;Initial Catalog=Database_QuanLyLuanVan;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BaoCaoTuan>(entity =>
            {
                entity.HasKey(e => e.MaBct)
                    .HasName("PK__BaoCaoTu__35217F3B972D7DED");

                entity.ToTable("BaoCaoTuan");

                entity.Property(e => e.MaBct)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("MaBCT");

                entity.Property(e => e.MaCb)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("MaCB");

                entity.Property(e => e.MaDeTai)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.MoTa).HasMaxLength(255);

                entity.Property(e => e.NgayBaoCao).HasColumnType("datetime");

                entity.Property(e => e.TenBct)
                    .HasMaxLength(255)
                    .HasColumnName("TenBCT");

                entity.HasOne(d => d.MaCbNavigation)
                    .WithMany(p => p.BaoCaoTuans)
                    .HasForeignKey(d => d.MaCb)
                    .HasConstraintName("fk_BaoCaoTuan_CanBo");

                entity.HasOne(d => d.MaDeTaiNavigation)
                    .WithMany(p => p.BaoCaoTuans)
                    .HasForeignKey(d => d.MaDeTai)
                    .HasConstraintName("fk_BaoCaoTuan_Detai");
            });

            modelBuilder.Entity<BaoVeLuanVan>(entity =>
            {
                entity.HasKey(e => e.MaBvlv)
                    .HasName("PK__BaoVeLua__8455DBFBC4AEA4A1");

                entity.ToTable("BaoVeLuanVan");

                entity.Property(e => e.MaBvlv)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("MaBVLV");

                entity.Property(e => e.MaCb)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("MaCB");

                entity.Property(e => e.MaDeTai)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.MaHoiDong)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.MaPhong)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.NoiDungDanhGia).HasMaxLength(255);

                entity.HasOne(d => d.MaCbNavigation)
                    .WithMany(p => p.BaoVeLuanVans)
                    .HasForeignKey(d => d.MaCb)
                    .HasConstraintName("fk_BaoVeLuanVan_CanBo");

                entity.HasOne(d => d.MaDeTaiNavigation)
                    .WithMany(p => p.BaoVeLuanVans)
                    .HasForeignKey(d => d.MaDeTai)
                    .HasConstraintName("fk_BaoVeLuanVan_DeTai");

                entity.HasOne(d => d.MaHoiDongNavigation)
                    .WithMany(p => p.BaoVeLuanVans)
                    .HasForeignKey(d => d.MaHoiDong)
                    .HasConstraintName("fk_BaoVeLuanVan_HoiDong");

                entity.HasOne(d => d.MaPhongNavigation)
                    .WithMany(p => p.BaoVeLuanVans)
                    .HasForeignKey(d => d.MaPhong)
                    .HasConstraintName("fk_BaoVeLuanVan_Phong");
            });

            modelBuilder.Entity<CanBo>(entity =>
            {
                entity.HasKey(e => e.MaCb)
                    .HasName("PK__CanBo__27258E1A99EF53BD");

                entity.ToTable("CanBo");

                entity.Property(e => e.MaCb)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("MaCB");

                entity.Property(e => e.Email).HasMaxLength(100);

                entity.Property(e => e.HoCb)
                    .HasMaxLength(50)
                    .HasColumnName("HoCB");

                entity.Property(e => e.MaNganh)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.MaQuyen)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.NgaySinh).HasColumnType("date");

                entity.Property(e => e.PassWords).HasMaxLength(50);

                entity.Property(e => e.Sdt)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("SDT");

                entity.Property(e => e.TenCb)
                    .HasMaxLength(20)
                    .HasColumnName("TenCB");

                entity.HasOne(d => d.MaNganhNavigation)
                    .WithMany(p => p.CanBos)
                    .HasForeignKey(d => d.MaNganh)
                    .HasConstraintName("fk_CanBo_Nganh");

                entity.HasOne(d => d.MaQuyenNavigation)
                    .WithMany(p => p.CanBos)
                    .HasForeignKey(d => d.MaQuyen)
                    .HasConstraintName("fk_CanBo_Quyen");
            });

            modelBuilder.Entity<DeTai>(entity =>
            {
                entity.HasKey(e => e.MaDeTai)
                    .HasName("PK__DeTai__9F967D5B43F6028B");

                entity.ToTable("DeTai");

                entity.Property(e => e.MaDeTai)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.HasOne(d => d.MaHuongDanNavigation)
                    .WithMany(p => p.DeTais)
                    .HasForeignKey(d => d.MaHuongDan)
                    .HasConstraintName("fk_DeTai_HuongDan");
            });

            modelBuilder.Entity<HoiDong>(entity =>
            {
                entity.HasKey(e => e.MaHoiDong)
                    .HasName("PK__HoiDong__998808B3CDFFE209");

                entity.ToTable("HoiDong");

                entity.Property(e => e.MaHoiDong)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.NgayBaoVeLuanVan).HasColumnType("datetime");

                entity.Property(e => e.TenHoiDong).HasMaxLength(255);
            });

            modelBuilder.Entity<HuongDan>(entity =>
            {
                entity.HasKey(e => e.MaHuongDan)
                    .HasName("PK__HuongDan__3D465C43A05F01AE");

                entity.ToTable("HuongDan");

                entity.Property(e => e.MaCb)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("MaCB");

                entity.Property(e => e.NamHuongDan).HasColumnType("date");

                entity.HasOne(d => d.MaCbNavigation)
                    .WithMany(p => p.HuongDans)
                    .HasForeignKey(d => d.MaCb)
                    .HasConstraintName("fk_HuongDan_CanBo");
            });

            modelBuilder.Entity<Khoa>(entity =>
            {
                entity.HasKey(e => e.MaKhoa)
                    .HasName("PK__Khoa__6539040543F03011");

                entity.ToTable("Khoa");

                entity.Property(e => e.MaKhoa)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.TenKhoa).HasMaxLength(100);
            });

            modelBuilder.Entity<LoaiPhong>(entity =>
            {
                entity.HasKey(e => e.MaLoaiPhong)
                    .HasName("PK__LoaiPhon__230212172A8C3871");

                entity.ToTable("LoaiPhong");

                entity.Property(e => e.MaLoaiPhong)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.TenLoaiPhong).HasMaxLength(100);
            });

            modelBuilder.Entity<Lop>(entity =>
            {
                entity.HasKey(e => e.MaLop)
                    .HasName("PK__Lop__3B98D2737EE1AA4E");

                entity.ToTable("Lop");

                entity.Property(e => e.MaLop)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.MaNganh)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.NienKhoa).HasColumnType("date");

                entity.Property(e => e.TenLop).HasMaxLength(100);

                entity.HasOne(d => d.MaNganhNavigation)
                    .WithMany(p => p.Lops)
                    .HasForeignKey(d => d.MaNganh)
                    .HasConstraintName("fk_lop_Nganh");
            });

            modelBuilder.Entity<Nganh>(entity =>
            {
                entity.HasKey(e => e.MaNganh)
                    .HasName("PK__Nganh__A2CEF50DAE9DF2D6");

                entity.ToTable("Nganh");

                entity.Property(e => e.MaNganh)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.MaKhoa)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.TenNganh).HasMaxLength(100);

                entity.HasOne(d => d.MaKhoaNavigation)
                    .WithMany(p => p.Nganhs)
                    .HasForeignKey(d => d.MaKhoa)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("fk_Nganh_MaKhoa");
            });

            modelBuilder.Entity<Nhom>(entity =>
            {
                entity.HasKey(e => e.MaNhom)
                    .HasName("PK__Nhom__234F91CD967783A1");

                entity.ToTable("Nhom");

                entity.Property(e => e.MaNhom)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.MaDeTai)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.MaSv)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("MaSV");

                entity.Property(e => e.NamLamKhoaLuan).HasColumnType("date");

                entity.Property(e => e.NgayTao).HasColumnType("datetime");

                entity.Property(e => e.TenNhom).HasMaxLength(255);

                entity.HasOne(d => d.MaDeTaiNavigation)
                    .WithMany(p => p.Nhoms)
                    .HasForeignKey(d => d.MaDeTai)
                    .HasConstraintName("fk_Nhom_DeTai");

                entity.HasOne(d => d.SinhVien)
                    .WithMany(p => p.Nhoms)
                    .HasForeignKey(d => new { d.MaSv, d.NamLamKhoaLuan })
                    .HasConstraintName("fk_Nhom_SinhVien");
            });

            modelBuilder.Entity<NhomBaoCaoTuan>(entity =>
            {
                entity.HasKey(e => e.MaNBct)
                    .HasName("PK__Nhom_Bao__8B3439FA191F9192");

                entity.ToTable("Nhom_BaoCaoTuan");

                entity.Property(e => e.MaNBct)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("MaN_BCT");

                entity.Property(e => e.MaBct)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("MaBCT");

                entity.Property(e => e.MaNhom)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.NgayBaoCao).HasColumnType("datetime");

                entity.Property(e => e.NoiDungCanLam).HasMaxLength(255);

                entity.Property(e => e.NoiDungHoanThanh).HasMaxLength(255);

                entity.HasOne(d => d.MaBctNavigation)
                    .WithMany(p => p.NhomBaoCaoTuans)
                    .HasForeignKey(d => d.MaBct)
                    .HasConstraintName("fk_Nhom_BaoCaoTuan_BaoCaoTuan");

                entity.HasOne(d => d.MaNhomNavigation)
                    .WithMany(p => p.NhomBaoCaoTuans)
                    .HasForeignKey(d => d.MaNhom)
                    .HasConstraintName("fk_Nhom_BaoCaoTuan_Nhom");
            });

            modelBuilder.Entity<Phong>(entity =>
            {
                entity.HasKey(e => e.MaPhong)
                    .HasName("PK__Phong__20BD5E5BE5EF55FD");

                entity.ToTable("Phong");

                entity.Property(e => e.MaPhong)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.MaLoaiPhong)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.TenPhong).HasMaxLength(255);

                entity.HasOne(d => d.MaLoaiPhongNavigation)
                    .WithMany(p => p.Phongs)
                    .HasForeignKey(d => d.MaLoaiPhong)
                    .HasConstraintName("fk_Phong_LoaiPhong");
            });

            modelBuilder.Entity<Quyen>(entity =>
            {
                entity.HasKey(e => e.MaQuyen)
                    .HasName("PK__Quyen__1D4B7ED4DA7B9824");

                entity.ToTable("Quyen");

                entity.Property(e => e.MaQuyen)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.TenQuyen).HasMaxLength(100);
            });

            modelBuilder.Entity<SinhVien>(entity =>
            {
                entity.HasKey(e => new { e.MaSv, e.NamLamKhoaLuan })
                    .HasName("PK__SinhVien__79FF547E246A22E4");

                entity.ToTable("SinhVien");

                entity.Property(e => e.MaSv)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("MaSV");

                entity.Property(e => e.NamLamKhoaLuan).HasColumnType("date");

                entity.Property(e => e.DiemLuanVan).HasDefaultValueSql("((0))");

                entity.Property(e => e.Email)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Ho).HasMaxLength(100);

                entity.Property(e => e.MaLop)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.MatKhau).HasMaxLength(100);

                entity.Property(e => e.NgaySinh).HasColumnType("date");

                entity.Property(e => e.Sdt)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("SDT");

                entity.Property(e => e.Ten).HasMaxLength(50);

                entity.HasOne(d => d.MaLopNavigation)
                    .WithMany(p => p.SinhViens)
                    .HasForeignKey(d => d.MaLop)
                    .HasConstraintName("fk_SinhVien_Lop");
            });

            modelBuilder.Entity<ThamGium>(entity =>
            {
                entity.HasKey(e => e.MaThamGia)
                    .HasName("PK__ThamGia__8FCB4CFB39016E17");

                entity.Property(e => e.MaThamGia).ValueGeneratedNever();

                entity.Property(e => e.MaCb)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("MaCB");

                entity.Property(e => e.MaHoiDong)
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.HasOne(d => d.MaCbNavigation)
                    .WithMany(p => p.ThamGia)
                    .HasForeignKey(d => d.MaCb)
                    .HasConstraintName("fk_ThamGia_CanBo");

                entity.HasOne(d => d.MaHoiDongNavigation)
                    .WithMany(p => p.ThamGia)
                    .HasForeignKey(d => d.MaHoiDong)
                    .HasConstraintName("fk_ThamGia_HoiDong");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
