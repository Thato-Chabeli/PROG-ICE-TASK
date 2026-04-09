namespace CampusManagementSystem.Models;

public class Person
{
    private int _id;
    private string _name;
    private string _email;

    public int Id
    {
        get => _id;
        set => _id = value > 0 ? value : throw new ArgumentException("Id must be greater than zero.");
    }

    public string Name
    {
        get => _name;
        set => _name = !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : throw new ArgumentException("Name is required.");
    }

    public string Email
    {
        get => _email;
        set => _email = !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : throw new ArgumentException("Email is required.");
    }

    public Person(int id, string name, string email)
    {
        _name = string.Empty;
        _email = string.Empty;

        Id = id;
        Name = name;
        Email = email;
    }

    public virtual string GetDetails()
    {
        return $"Id: {Id}, Name: {Name}, Email: {Email}";
    }
}
