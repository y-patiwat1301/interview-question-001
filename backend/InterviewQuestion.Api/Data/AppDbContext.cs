using InterviewQuestion.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace InterviewQuestion.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Person> Persons => Set<Person>();

    public DbSet<Occupation> Occupations => Set<Occupation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Person>(entity =>
        {
            entity.ToTable("persons");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.FirstName)
                .HasColumnName("first_name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.LastName)
                .HasColumnName("last_name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Email)
                .HasColumnName("email")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(x => x.Phone)
                .HasColumnName("phone")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.ProfileBase64)
                .HasColumnName("profile_base64")
                .IsRequired();

            entity.Property(x => x.BirthDay)
                .HasColumnName("birth_day")
                .HasColumnType("date")
                .IsRequired();

            entity.Property(x => x.OccupationId)
                .HasColumnName("occupation_id")
                .IsRequired();

            entity.Property(x => x.Sex)
                .HasColumnName("sex")
                .HasMaxLength(1)
                .IsRequired();

            entity.Property(x => x.CreateDate)
                .HasColumnName("create_date")
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

            entity.Property(x => x.UpdateDate)
                .HasColumnName("update_date")
                .HasColumnType("datetime2");

            entity.HasOne<Occupation>()
                .WithMany()
                .HasForeignKey(x => x.OccupationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Occupation>(entity =>
        {
            entity.ToTable("occupations");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true)
                .IsRequired();

            entity.Property(x => x.CreateDate)
                .HasColumnName("create_date")
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();
        });
    }
}