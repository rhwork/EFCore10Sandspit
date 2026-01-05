using Microsoft.EntityFrameworkCore;

namespace EFCore10Sandspit;

public class TestDbContext : DbContext
{
    public DbSet<PersonAggregateRoot> Persons => Set<PersonAggregateRoot>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=.;database=EFCore10Sandspit;trusted_connection=yes;Encrypt=False;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PersonAggregateRoot>(entity =>
        {
            entity.PrimitiveCollection(x => x.PrimitiveCol);
            entity.ComplexProperty(o => o.Address, b =>
            {
                b.ComplexProperty(o => o.Nested);
                b.ToJson();
            });

            entity.ComplexCollection(o => o.Employments, b =>
            {
                b.ToJson();
            });

            //entity.OwnsOne(o => o.Address, b =>
            //{
            //    b.OwnsOne(o => o.Nested);
            //    b.ToJson();
            //});

            //entity.OwnsMany(o => o.Employments, b =>
            //{
            //    b.ToJson();
            //});
        });
    }
}
