using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class TrainerConfiguration : GymUserConfiguration<Trainer>
    {
        public override void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);
            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
            
            builder.Property(x  => x.HireDate)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
