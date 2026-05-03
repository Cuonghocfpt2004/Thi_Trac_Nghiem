using Microsoft.EntityFrameworkCore;
using ThiTracNghiem.Web.Entities;

namespace ThiTracNghiem.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<MeterReading> MeterReadings => Set<MeterReading>();
    public DbSet<WaterBill> WaterBills => Set<WaterBill>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<QuestionOption> QuestionOptions => Set<QuestionOption>();
    public DbSet<ExamSession> ExamSessions => Set<ExamSession>();
    public DbSet<ExamAttempt> ExamAttempts => Set<ExamAttempt>();
    public DbSet<ExamAttemptQuestion> ExamAttemptQuestions => Set<ExamAttemptQuestion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasIndex(x => x.Username).IsUnique();
            entity.HasIndex(x => x.EmployeeCode).IsUnique();
            entity.Property(x => x.EmployeeCode).HasMaxLength(20);
            entity.Property(x => x.Username).HasMaxLength(50);
            entity.Property(x => x.FullName).HasMaxLength(150);
            entity.Property(x => x.Email).HasMaxLength(150);
            entity.Property(x => x.Department).HasMaxLength(100);
            entity.Property(x => x.PhoneNumber).HasMaxLength(20);
            entity.Property(x => x.Role).HasMaxLength(20);
            entity.Property(x => x.PasswordHash).HasMaxLength(500);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasIndex(x => x.CustomerCode).IsUnique();
            entity.HasIndex(x => x.MeterSerial).IsUnique();
            entity.Property(x => x.CustomerCode).HasMaxLength(20);
            entity.Property(x => x.FullName).HasMaxLength(150);
            entity.Property(x => x.Address).HasMaxLength(250);
            entity.Property(x => x.PhoneNumber).HasMaxLength(20);
            entity.Property(x => x.MeterSerial).HasMaxLength(50);
            entity.Property(x => x.Note).HasMaxLength(1000);
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
        });

        modelBuilder.Entity<MeterReading>(entity =>
        {
            entity.HasIndex(x => new { x.CustomerId, x.BillingMonth }).IsUnique();
            entity.Property(x => x.Note).HasMaxLength(1000);
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
            entity.Property(x => x.TotalAmount).HasPrecision(18, 2);
            entity.HasOne(x => x.Customer)
                .WithMany(x => x.MeterReadings)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.RecordedByUser)
                .WithMany(x => x.RecordedMeterReadings)
                .HasForeignKey(x => x.RecordedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<WaterBill>(entity =>
        {
            entity.HasIndex(x => x.BillCode).IsUnique();
            entity.HasIndex(x => new { x.CustomerId, x.BillingMonth }).IsUnique();
            entity.HasIndex(x => x.MeterReadingId).IsUnique();
            entity.Property(x => x.BillCode).HasMaxLength(30);
            entity.Property(x => x.Note).HasMaxLength(1000);
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.HasOne(x => x.Customer)
                .WithMany(x => x.WaterBills)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.MeterReading)
                .WithOne(x => x.WaterBill)
                .HasForeignKey<WaterBill>(x => x.MeterReadingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(x => x.Code).HasMaxLength(20);
            entity.Property(x => x.Name).HasMaxLength(150);
            entity.HasOne(x => x.ManagerUser)
                .WithMany(x => x.ManagedSubjects)
                .HasForeignKey(x => x.ManagerUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.Property(x => x.Content).HasMaxLength(2000);
            entity.Property(x => x.Explanation).HasMaxLength(2000);
            entity.Property(x => x.CorrectTextAnswer).HasMaxLength(500);
            entity.HasOne(x => x.Subject)
                .WithMany(x => x.Questions)
                .HasForeignKey(x => x.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<QuestionOption>(entity =>
        {
            entity.Property(x => x.Content).HasMaxLength(500);
            entity.HasOne(x => x.Question)
                .WithMany(x => x.Options)
                .HasForeignKey(x => x.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ExamSession>(entity =>
        {
            entity.Property(x => x.Title).HasMaxLength(150);
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.HasOne(x => x.Subject)
                .WithMany(x => x.ExamSessions)
                .HasForeignKey(x => x.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedSessions)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExamAttempt>(entity =>
        {
            entity.HasIndex(x => new { x.ExamSessionId, x.StudentUserId }).IsUnique();
            entity.Property(x => x.Status).HasMaxLength(20);
            entity.HasOne(x => x.ExamSession)
                .WithMany(x => x.Attempts)
                .HasForeignKey(x => x.ExamSessionId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.StudentUser)
                .WithMany(x => x.Attempts)
                .HasForeignKey(x => x.StudentUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExamAttemptQuestion>(entity =>
        {
            entity.Property(x => x.Prompt).HasMaxLength(4000);
            entity.Property(x => x.OptionsJson).HasMaxLength(4000);
            entity.Property(x => x.CorrectTextAnswer).HasMaxLength(500);
            entity.Property(x => x.AnswerText).HasMaxLength(1000);
            entity.HasOne(x => x.ExamAttempt)
                .WithMany(x => x.Questions)
                .HasForeignKey(x => x.ExamAttemptId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
