using EFCore10Sandspit;
using Microsoft.EntityFrameworkCore;

var dbContext = new TestDbContext();
dbContext.Database.EnsureDeleted();
dbContext.Database.EnsureCreated();

var person = PersonAggregateRoot.CreateNew("John Doe");
person.AddEmployment(EmploymentEntity.CreateNew("Acme Corp"));
person.AddEmployment(EmploymentEntity.CreateNew("Acme Corp 2"));
var address = AddressEntity.CreateNew("123 Main St123 Main", "Metropolis");
address.SetNestedEntity(NestedEntity.CreateNew("Some Value"));
person.SetAddress(address);
dbContext.Persons.Add(person);
dbContext.SaveChanges();


var newDbContext = new TestDbContext();
var retrievedPerson = newDbContext.Persons.First();
retrievedPerson.Employments.First().SetCompanyName("Test");
retrievedPerson.DeleteNestedAddress();

var changeTrackerEntityEntries = newDbContext.ChangeTracker.Entries();

changeTrackerEntityEntries.ToList().ForEach(e =>
{
    Console.WriteLine($"Entity: {e.Entity.GetType().Name}, State: {e.State}");

    foreach (var property in e.Properties)
    {
        Console.WriteLine($" {property.Metadata.Name}: {property.CurrentValue} (Modified: {property.IsModified})");
    }

    foreach (var complexProperty1 in e.ComplexProperties)
    {
        Console.WriteLine($" ComplexProperty: {complexProperty1.Metadata.Name}: (Modified: {complexProperty1.IsModified})");

        foreach (var complexProperty2 in complexProperty1.ComplexProperties)
        {
            Console.WriteLine($"  ComplexProperty: {complexProperty2.Metadata.Name}: (Modified: {complexProperty2.IsModified})");
            Console.WriteLine($"  Expecting ComplexProperty Entity to be NestedEntity but found: {complexProperty2.EntityEntry.Entity.GetType().Name} and expected State to be Deleted but found: {complexProperty2.EntityEntry.State}");
        }
    }

    Console.WriteLine("--------------");
});
newDbContext.SaveChanges();



