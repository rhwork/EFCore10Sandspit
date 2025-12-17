using Microsoft.EntityFrameworkCore;

namespace EFCore10Sandspit;

public class TestDbContext : DbContext
{

    public DbSet<Person> Persons => Set<Person>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=.;database=EFCore10Sandspit;trusted_connection=yes;Encrypt=False;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>(entity =>
        {
            entity.ComplexProperty(o => o.Address, b =>
            {
                b.Property(x => x.Street);
                b.ComplexProperty(o => o.Nested, e => e.HasJsonPropertyName("_nested"));
                b.ToJson();
            });

            entity.ComplexCollection(o => o.Employments, b =>
            {
                b.ToJson();
            });
        });
    }

    public override int SaveChanges()
    {
        //ChangeTracker.Entries().ToList().ForEach(
        //    x =>
        //    {
        //        if (x.Entity is Address)
        //        {
        //            var addressEntry = x.Entity as Address;
        //            if (addressEntry.Nested is null)
        //                return;

        //            var nestedEntry = Entry(addressEntry.Nested);

        //            var property = nestedEntry.Property("AddressIdentifier");
        //            property.CurrentValue = addressEntry.Id;
        //        }
        //    });

        return base.SaveChanges();
    }
}

public class Person
{
    private Person() { }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public Address Address { get; private set; } = default!;
    public List<Employment> _employments = [];
    public List<Employment> Employments => _employments;

    public static Person CreateNew(string name)
    {
        return new Person
        {
            Id = Guid.NewGuid(),
            Name = name
        };
    }

    public void SetAddress(Address address)
    {
        Address = address;
    }

    public void SetNestedAddress(NestedEntity nested)
    {
        Address.SetNestedEntity(nested);
    }

    public void AddEmployment(Employment employment)
    {
        _employments.Add(employment);
    }
}

public class Employment
{
    private Employment() { }

    public Guid Id { get; private set; }
    public string CompanyName { get; private set; } = default!;

    public static Employment CreateNew(string companyName)
    {
        return new Employment
        {
            Id = Guid.NewGuid(),
            CompanyName = companyName
        };
    }

    internal void SetCompanyName(string v)
    {
        CompanyName = v;
    }
}


public class Address
{
    private Address() { }

    public Guid Id { get; private set; }
    public string Street { get; private set; } = default!;
    public string City { get; private set; } = default!;
    public NestedEntity Nested { get; private set; } = default!;

    public static Address CreateNew(string street, string city)
    {
        return new Address
        {
            Id = Guid.NewGuid(),
            Street = street,
            City = city,
        };
    }

    public void SetNestedEntity(NestedEntity nested)
    {
        Nested = nested;
    }
}

public class NestedEntity
{
    private NestedEntity() { }

    public Guid Id { get; private set; }
    public string Text { get; private set; } = default!;

    public void SetValue(string x)
    {
        Text = x;
    }

    public static NestedEntity CreateNew(string text)
    {
        return new NestedEntity
        {
            Id = Guid.NewGuid(),
            Text = text
        };
    }
}
