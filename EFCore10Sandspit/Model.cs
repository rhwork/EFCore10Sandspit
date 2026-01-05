namespace EFCore10Sandspit;


public class PersonAggregateRoot
{
    private PersonAggregateRoot() { }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public AddressEntity Address { get; private set; } = default!;
    public List<EmploymentEntity> _employments = [];
    public List<EmploymentEntity> Employments => _employments;
    public List<string> PrimitiveCol = new List<string>();

    public static PersonAggregateRoot CreateNew(string name)
    {
        return new PersonAggregateRoot
        {
            Id = Guid.NewGuid(),
            Name = name
        };
    }

    public void SetAddress(AddressEntity address) => Address = address;

    public void UpdateNestedAddress(NestedEntity nested) => Address.SetNestedEntity(nested);

    public void DeleteNestedAddress() => Address.RemoveNested();

    public void AddEmployment(EmploymentEntity employment) => _employments.Add(employment);

    public void AddToPrimitiveCol(string value) => PrimitiveCol.Add(value);
}

public class EmploymentEntity
{
    private EmploymentEntity() { }

    public Guid Id { get; private set; }
    public string CompanyName { get; private set; } = default!;

    public static EmploymentEntity CreateNew(string companyName)
    {
        return new EmploymentEntity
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


public class AddressEntity
{
    private AddressEntity() { }

    public Guid Id { get; private set; }
    public string Street { get; private set; } = default!;
    public string City { get; private set; } = default!;
    public NestedEntity? Nested { get; private set; }

    public static AddressEntity CreateNew(string street, string city)
    {
        return new AddressEntity
        {
            Id = Guid.NewGuid(),
            Street = street,
            City = city,
        };
    }

    public void SetNestedEntity(NestedEntity nested) => Nested = nested;

    public void RemoveNested() => Nested = null;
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

