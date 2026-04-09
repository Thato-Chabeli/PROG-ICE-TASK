namespace CampusManagementSystem.Models;

public class Lecturer : Person
{
    private string _employeeId;
    private string _department;

    public string EmployeeId
    {
        get => _employeeId;
        set => _employeeId = !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : throw new ArgumentException("Employee ID is required.");
    }

    public string Department
    {
        get => _department;
        set => _department = !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : throw new ArgumentException("Department is required.");
    }

    public Lecturer(int id, string name, string email, string employeeId, string department)
        : base(id, name, email)
    {
        _employeeId = string.Empty;
        _department = string.Empty;

        EmployeeId = employeeId;
        Department = department;
    }

    public override string GetDetails()
    {
        return $"{base.GetDetails()}, Employee ID: {EmployeeId}, Department: {Department}";
    }
}
