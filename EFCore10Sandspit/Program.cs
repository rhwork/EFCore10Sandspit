using EFCore10Sandspit;
using Microsoft.EntityFrameworkCore;

var dbContext = new TestDbContext();
dbContext.Database.EnsureDeleted();
dbContext.Database.EnsureCreated();

var person = Person.CreateNew("John Doe");
person.AddEmployment(Employment.CreateNew("Acme Corp"));
person.AddEmployment(Employment.CreateNew("Acme Corp 2"));
var address = Address.CreateNew("123 Main St123 Main", "Metropolis");
address.SetNestedEntity(NestedEntity.CreateNew("Some Value"));
person.SetAddress(address);

dbContext.Persons.Add(person);

dbContext.SaveChanges();


var newDbContext = new TestDbContext();
var retrievedPerson = newDbContext.Persons.First();
retrievedPerson.Employments.First().SetCompanyName("Test");
retrievedPerson.Address.SetNestedEntity(NestedEntity.CreateNew("fjsdjfljdslf"));
newDbContext.SaveChanges();
newDbContext.ChangeTracker.Entries().ToList().ForEach(e =>
{
    Console.WriteLine($"Entity: {e.Entity.GetType().Name}, State: {e.State}");
    foreach (var property in e.Properties)
    {
        Console.WriteLine(property.Metadata.Name + ": " + property.CurrentValue + " (Modified: " + property.IsModified + ")");
    }

    Console.WriteLine("--------------");
});


