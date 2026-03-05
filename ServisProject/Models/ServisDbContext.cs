using Microsoft.EntityFrameworkCore;

namespace ServisProject.Models;

public partial class ServisDbContext : DbContext
{
    public ServisDbContext()
    {
    }

    public ServisDbContext(DbContextOptions<ServisDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Model> Models { get; set; }

    public virtual DbSet<PayStatus> PayStatuses { get; set; }

    public virtual DbSet<RideStatus> RideStatuses { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SamokatStatus> SamokatStatuses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=servis_db;Username=postgres;Password=1111");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Model>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("models_pkey");

            entity.ToTable("models");

            entity.HasIndex(e => e.ModelName, "models_model_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Bac).HasColumnName("bac");
            entity.Property(e => e.Energy).HasColumnName("energy");
            entity.Property(e => e.MaxSpeed).HasColumnName("max_speed");
            entity.Property(e => e.ModelName).HasColumnName("model_name");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.Weiht).HasColumnName("weiht");
        });

        modelBuilder.Entity<PayStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pay_statuses_pkey");

            entity.ToTable("pay_statuses");

            entity.HasIndex(e => e.PayStatusName, "pay_statuses_pay_status_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PayStatusName).HasColumnName("pay_status_name");
        });

        modelBuilder.Entity<RideStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ride_statuses_pkey");

            entity.ToTable("ride_statuses");

            entity.HasIndex(e => e.RideStatusName, "ride_statuses_ride_status_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RideStatusName).HasColumnName("ride_status_name");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.RoleName, "roles_role_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RoleName).HasColumnName("role_name");
        });

        modelBuilder.Entity<SamokatStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("samokat_statuses_pkey");

            entity.ToTable("samokat_statuses");

            entity.HasIndex(e => e.SamokatStatusName, "samokat_statuses_samokat_status_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.SamokatStatusName).HasColumnName("samokat_status_name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.HasIndex(e => e.Phone, "users_phone_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.FullName).HasColumnName("full_name");
            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.Pass).HasColumnName("pass");
            entity.Property(e => e.Phone).HasColumnName("phone");
            entity.Property(e => e.RegistrationDate).HasColumnName("registration_date");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("users_id_role_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
