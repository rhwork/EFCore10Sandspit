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
retrievedPerson.Address.Nested.SetValue("dsfdsf");
newDbContext.ChangeTracker.Entries().ToList().ForEach(e =>
{
   Console.WriteLine($"Entity: {e.Entity.GetType().Name}, State: {e.State}");
    foreach (var complexProperty1 in e.ComplexProperties)
    {
        Console.WriteLine(complexProperty1.Metadata.Name + ": " + complexProperty1.CurrentValue + " (Modified: " + complexProperty1.IsModified + ")");
        foreach (var complexProperty2 in complexProperty1.ComplexProperties)
        {
            Console.WriteLine(complexProperty2.Metadata.Name + ": " + complexProperty2.CurrentValue + " (Modified: " + complexProperty2.IsModified + ")");

            foreach (var property in complexProperty2.Properties)
            {
                Console.WriteLine(property.Metadata.Name + ": " + property.CurrentValue + " (Modified: " + property.IsModified + ")");
            }
        }
    }

    foreach (var property in e.Properties)
    {
        Console.WriteLine(property.Metadata.Name + ": " + property.CurrentValue + " (Modified: " + property.IsModified + ")");
    }

    Console.WriteLine("--------------");
});
newDbContext.SaveChanges();



