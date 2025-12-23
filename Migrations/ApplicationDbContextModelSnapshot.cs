using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using TrackAttend.Data;

#nullable disable

namespace TrackAttend.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    partial class ApplicationDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder.HasAnnotation("ProductVersion", "8.0.0");

            modelBuilder.Entity("TrackAttend.Models.Attendance", b =>
            {
                b.Property<int>("AttendanceID")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<DateTime>("Date")
                    .HasColumnType("TEXT");

                b.Property<string>("Remarks")
                    .HasMaxLength(500)
                    .HasColumnType("TEXT");

                b.Property<DateTime>("RecordedAt")
                    .HasColumnType("TEXT");

                b.Property<int>("Status")
                    .HasColumnType("INTEGER");

                b.Property<int>("StudentID")
                    .HasColumnType("INTEGER");

                b.HasKey("AttendanceID");

                b.HasIndex("Date");

                b.HasIndex("StudentID");

                b.ToTable("Attendances");
            });

            modelBuilder.Entity("TrackAttend.Models.Student", b =>
            {
                b.Property<int>("StudentID")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<string>("Class")
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnType("TEXT");

                b.Property<string>("ContactInfo")
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasColumnType("TEXT");

                b.Property<DateTime>("CreatedAt")
                    .HasColumnType("TEXT");

                b.Property<string>("Name")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("TEXT");

                b.HasKey("StudentID");

                b.HasIndex("Class");

                b.ToTable("Students");
            });

            modelBuilder.Entity("TrackAttend.Models.Attendance", b =>
            {
                b.HasOne("TrackAttend.Models.Student", "Student")
                    .WithMany("Attendances")
                    .HasForeignKey("StudentID")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("Student");
            });

            modelBuilder.Entity("TrackAttend.Models.Student", b =>
            {
                b.Navigation("Attendances");
            });
#pragma warning restore 612, 618
        }
    }
}
