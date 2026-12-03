using Cifrofoto.Coursework.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace Cifrofoto.Coursework.Migrations
{
    [DbContext(typeof(StudioDb))]
    [Migration("20261203161157_AddServices")]
    partial class AddServices
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder.HasAnnotation("ProductVersion", "8.0.22");

            modelBuilder.Entity("Cifrofoto.Coursework.Models.Client", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<string>("Email")
                        .HasMaxLength(150)
                        .HasColumnType("TEXT");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("TEXT");

                    b.Property<string>("Phone")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.HasIndex("Phone")
                        .IsUnique();

                    b.ToTable("Clients");
                });

            modelBuilder.Entity("Cifrofoto.Coursework.Models.PrintFormat", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<int>("HeightMm")
                        .HasColumnType("INTEGER");

                    b.Property<int>("WidthMm")
                        .HasColumnType("INTEGER");

                    b.HasKey("Id");

                    b.HasIndex("WidthMm", "HeightMm")
                        .IsUnique();

                    b.ToTable("PrintFormats", t =>
                        {
                            t.HasCheckConstraint("CK_PrintFormats_PositiveDimensions", "WidthMm > 0 AND HeightMm > 0");
                        });

                    b.HasData(
                        new
                        {
                            Id = 1,
                            HeightMm = 45,
                            WidthMm = 35
                        });
                });

            modelBuilder.Entity("Cifrofoto.Coursework.Models.ServiceCategory", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.HasIndex("Name")
                        .IsUnique();

                    b.ToTable("ServiceCategories");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            Name = "Фото на документы"
                        });
                });

            modelBuilder.Entity("Cifrofoto.Coursework.Models.StudioService", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<bool>("Active")
                        .HasColumnType("INTEGER");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("TEXT");

                    b.Property<int>("PriceKopecks")
                        .HasColumnType("INTEGER");

                    b.Property<int>("PrintFormatId")
                        .HasColumnType("INTEGER");

                    b.Property<int>("ServiceCategoryId")
                        .HasColumnType("INTEGER");

                    b.HasKey("Id");

                    b.HasIndex("PrintFormatId");

                    b.HasIndex("ServiceCategoryId");

                    b.ToTable("Services", t =>
                        {
                            t.HasCheckConstraint("CK_Services_NonNegativePrice", "PriceKopecks >= 0");
                        });
                });

            modelBuilder.Entity("Cifrofoto.Coursework.Models.StudioService", b =>
                {
                    b.HasOne("Cifrofoto.Coursework.Models.PrintFormat", "PrintFormat")
                        .WithMany()
                        .HasForeignKey("PrintFormatId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Cifrofoto.Coursework.Models.ServiceCategory", "Category")
                        .WithMany()
                        .HasForeignKey("ServiceCategoryId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Category");

                    b.Navigation("PrintFormat");
                });
#pragma warning restore 612, 618
        }
    }
}
