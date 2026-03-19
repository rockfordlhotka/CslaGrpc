using Csla;

namespace CslaGrpc.BusinessObjects;

[Serializable]
public class PersonEdit : BusinessBase<PersonEdit>
{
    public static readonly PropertyInfo<int> IdProperty =
        RegisterProperty<int>(nameof(Id));

    public static readonly PropertyInfo<string?> FirstNameProperty =
        RegisterProperty<string?>(nameof(FirstName));

    public static readonly PropertyInfo<string?> LastNameProperty =
        RegisterProperty<string?>(nameof(LastName));

    public int Id
    {
        get => GetProperty(IdProperty);
        private set => LoadProperty(IdProperty, value);
    }

    public string? FirstName
    {
        get => GetProperty(FirstNameProperty);
        set => SetProperty(FirstNameProperty, value);
    }

    public string? LastName
    {
        get => GetProperty(LastNameProperty);
        set => SetProperty(LastNameProperty, value);
    }

    [Create]
    private void Create()
    {
        Id = 0;
        LoadProperty(FirstNameProperty, null);
        LoadProperty(LastNameProperty, null);
        BusinessRules.CheckRules();
    }

    [Fetch]
    private void Fetch(int id)
    {
        Id = id;
        (string first, string last) = id switch
        {
            1 => ("John", "Doe"),
            2 => ("Jane", "Smith"),
            3 => ("Bob", "Johnson"),
            _ => ($"Person{id}", "Unknown")
        };
        LoadProperty(FirstNameProperty, first);
        LoadProperty(LastNameProperty, last);
    }

    [Insert]
    private void Insert()
    {
        Console.WriteLine($"[PersonEdit] Insert called for {FirstName} {LastName}");
    }

    [Update]
    private void Update()
    {
        Console.WriteLine($"[PersonEdit] Update called for Id={Id}, {FirstName} {LastName}");
    }

    [DeleteSelf]
    private void DeleteSelf()
    {
        Console.WriteLine($"[PersonEdit] DeleteSelf called for Id={Id}");
    }

    [Delete]
    private void Delete(int id)
    {
        Console.WriteLine($"[PersonEdit] Delete called for Id={id}");
    }
}
