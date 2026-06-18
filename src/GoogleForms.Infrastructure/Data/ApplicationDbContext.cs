using GoogleForms.Core.Models;
using GoogleForms.Core.Enums;
using GoogleForms.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace GoogleForms.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    private readonly IEncryptionService? _encryption;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,
        IEncryptionService? encryption = null) : base(options)
    {
        _encryption = encryption;
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Form> Forms => Set<Form>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<QuestionOption> QuestionOptions => Set<QuestionOption>();
    public DbSet<FormResponse> Responses => Set<FormResponse>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        // ---- User ----
        mb.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.Username).HasMaxLength(100).IsRequired();
            e.Property(u => u.Email).HasMaxLength(200).IsRequired();
            e.HasIndex(u => u.Username).IsUnique();
            e.HasIndex(u => u.Email).IsUnique();
        });

        // ---- Form ----
        mb.Entity<Form>(e =>
        {
            e.HasKey(f => f.Id);
            e.Property(f => f.Title).HasMaxLength(200).IsRequired();
            e.Property(f => f.Description).HasMaxLength(1000);
            e.Property(f => f.ShareToken).HasMaxLength(50);
            e.HasOne(f => f.User)
             .WithMany(u => u.Forms)
             .HasForeignKey(f => f.UserId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ---- Question ----
        mb.Entity<Question>(e =>
        {
            e.HasKey(q => q.Id);
            e.Property(q => q.QuestionText).HasMaxLength(500).IsRequired();
            e.Property(q => q.QuestionTextAR).HasMaxLength(500);
            e.HasOne(q => q.Form)
             .WithMany(f => f.Questions)
             .HasForeignKey(q => q.FormId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ---- QuestionOption ----
        mb.Entity<QuestionOption>(e =>
        {
            e.HasKey(o => o.Id);
            e.Property(o => o.OptionText).HasMaxLength(300).IsRequired();
            e.Property(o => o.OptionTextAR).HasMaxLength(300);
            e.HasOne(o => o.Question)
             .WithMany(q => q.Options)
             .HasForeignKey(o => o.QuestionId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ---- FormResponse ----
        mb.Entity<FormResponse>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.AnswersJson).HasColumnType("nvarchar(max)").IsRequired();
            e.Property(r => r.RespondentIdentifier).HasMaxLength(300);
            e.Property(r => r.IpAddress).HasMaxLength(50);
            e.HasOne(r => r.Form)
             .WithMany(f => f.Responses)
             .HasForeignKey(r => r.FormId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ---- Seed Data ----
        mb.Entity<User>().HasData(
            new User { Id = 1, Username = "admin", Email = "admin@dga.gov.sa",
                       Type = UserType.Admin, IsActive = true,
                       CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 2, Username = "creator1", Email = "creator1@dga.gov.sa",
                       Type = UserType.Creator, IsActive = true,
                       CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}
