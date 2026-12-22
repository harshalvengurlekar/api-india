using ApiIndia.Api.Data.Audit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiIndia.Api.Data.Configurations.Audit;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("audit_log");
        builder.HasKey(x => x.Id).HasName("audit_log_pkey");
        builder.Property(x => x.Id).UseIdentityAlwaysColumn();
        builder.Property(x => x.OldData).HasColumnType("jsonb");
        builder.Property(x => x.NewData).HasColumnType("jsonb");
        builder.Property(x => x.ChangedBy).HasDefaultValueSql("CURRENT_USER");
        builder.Property(x => x.ChangedAt).HasDefaultValueSql("now()");

        builder.ToTable(t => t.HasCheckConstraint("audit_log_operation_check", "operation IN ('INSERT', 'UPDATE', 'DELETE')"));
    }
}
