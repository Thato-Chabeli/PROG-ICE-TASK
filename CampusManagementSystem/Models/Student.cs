namespace CampusManagementSystem.Models;

public class Student : Person
{
    private string _studentNumber;

    public string StudentNumber
    {
        get => _studentNumber;
        set => _studentNumber = !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : throw new ArgumentException("Student number is required.");
    }

    public string Course { get; set; }
    public List<double> Marks { get; set; }

    public Student(int id, string name, string email, string studentNumber)
        : base(id, name, email)
    {
        _studentNumber = string.Empty;
        StudentNumber = studentNumber;
        Course = "Not Assigned";
        Marks = new List<double>();
    }

    public override string GetDetails()
    {
        return $"{base.GetDetails()}, Student Number: {StudentNumber}, Course: {Course}, Marks Count: {Marks.Count}";
    }
}
