namespace CampusManagementSystem.Models;

public class Course
{
    private string _courseCode;
    private string _courseName;

    public string CourseCode
    {
        get => _courseCode;
        set => _courseCode = !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : throw new ArgumentException("Course code is required.");
    }

    public string CourseName
    {
        get => _courseName;
        set => _courseName = !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : throw new ArgumentException("Course name is required.");
    }

    public Course(string courseCode, string courseName)
    {
        _courseCode = string.Empty;
        _courseName = string.Empty;

        CourseCode = courseCode;
        CourseName = courseName;
    }

    public string GetDetails()
    {
        return $"Course Code: {CourseCode}, Course Name: {CourseName}";
    }
}
