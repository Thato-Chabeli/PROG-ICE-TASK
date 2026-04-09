using CampusManagementSystem.Models;

// In-memory collections for this console demo.
List<Student> students = new List<Student>();
List<Lecturer> lecturers = new List<Lecturer>();
List<Course> courses = new List<Course>();

bool isRunning = true;

while (isRunning)
{
    // Main menu loop.
    ShowMenu();
    Console.Write("Choose an option (1-7): ");
    string? choice = Console.ReadLine();

    try
    {
        // Route the selected menu option to the matching feature.
        switch (choice)
        {
            case "1":
                RegisterStudent(students);
                break;
            case "2":
                AddLecturer(lecturers);
                break;
            case "3":
                CreateCourse(courses);
                break;
            case "4":
                AssignStudentToCourse(students, courses);
                break;
            case "5":
                CaptureMarks(students);
                break;
            case "6":
                ViewReports(students, lecturers, courses);
                break;
            case "7":
                isRunning = false;
                Console.WriteLine("Exiting system...");
                break;
            default:
                Console.WriteLine("Invalid option. Please choose 1-7.");
                break;
        }
    }
    catch (Exception ex)
    {
        // Final safety net for unexpected runtime errors.
        Console.WriteLine($"An unexpected error occurred: {ex.Message}");
    }
    finally
    {
        // Keep console readable between actions.
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
        Console.Clear();
    }
}

return;

static void ShowMenu()
{
    Console.WriteLine("===== CAMPUS MANAGEMENT SYSTEM =====");
    Console.WriteLine("1. Register Student");
    Console.WriteLine("2. Add Lecturer");
    Console.WriteLine("3. Create Course");
    Console.WriteLine("4. Assign Student to Course");
    Console.WriteLine("5. Capture Marks");
    Console.WriteLine("6. View Reports");
    Console.WriteLine("7. Exit");
    Console.WriteLine("====================================");
}

static void RegisterStudent(List<Student> students)
{
    Console.WriteLine("---- Register Student ----");
    // Collect required student details with validation helpers.
    Console.Write("ID: ");
    int id = ReadPositiveInt();
    Console.Write("Name: ");
    string name = ReadRequiredString();
    Console.Write("Email: ");
    string email = ReadRequiredString();
    Console.Write("Student Number: ");
    string studentNumber = ReadRequiredString();

    Student student = new Student(id, name, email, studentNumber);
    students.Add(student);
    Console.WriteLine("Student registered successfully.");
}

static void AddLecturer(List<Lecturer> lecturers)
{
    Console.WriteLine("---- Add Lecturer ----");
    // Collect required lecturer details with validation helpers.
    Console.Write("ID: ");
    int id = ReadPositiveInt();
    Console.Write("Name: ");
    string name = ReadRequiredString();
    Console.Write("Email: ");
    string email = ReadRequiredString();
    Console.Write("Employee ID: ");
    string employeeId = ReadRequiredString();
    Console.Write("Department: ");
    string department = ReadRequiredString();

    Lecturer lecturer = new Lecturer(id, name, email, employeeId, department);
    lecturers.Add(lecturer);
    Console.WriteLine("Lecturer added successfully.");
}

static void CreateCourse(List<Course> courses)
{
    Console.WriteLine("---- Create Course ----");
    Console.Write("Course Code: ");
    string code = ReadRequiredString();
    Console.Write("Course Name: ");
    string name = ReadRequiredString();

    if (courses.Any(c => c.CourseCode.Equals(code, StringComparison.OrdinalIgnoreCase)))
    {
        // Prevent duplicate course codes.
        Console.WriteLine("A course with this code already exists.");
        return;
    }

    courses.Add(new Course(code, name));
    Console.WriteLine("Course created successfully.");
}

static void AssignStudentToCourse(List<Student> students, List<Course> courses)
{
    Console.WriteLine("---- Assign Student to Course ----");
    // Cannot assign if either list is empty.
    if (students.Count == 0 || courses.Count == 0)
    {
        Console.WriteLine("Missing data: You must have at least one student and one course.");
        return;
    }

    Console.Write("Student Number: ");
    string studentNumber = ReadRequiredString();
    Student? student = students.FirstOrDefault(s =>
        s.StudentNumber.Equals(studentNumber, StringComparison.OrdinalIgnoreCase));

    if (student is null)
    {
        Console.WriteLine("Student not found.");
        return;
    }

    Console.Write("Course Code: ");
    string courseCode = ReadRequiredString();
    Course? course = courses.FirstOrDefault(c =>
        c.CourseCode.Equals(courseCode, StringComparison.OrdinalIgnoreCase));

    if (course is null)
    {
        Console.WriteLine("Course not found.");
        return;
    }

    student.Course = course.CourseName;
    Console.WriteLine($"Assigned {student.Name} to {course.CourseName}.");
}

static void CaptureMarks(List<Student> students)
{
    Console.WriteLine("---- Capture Marks ----");
    // Marks can only be captured for an existing student.
    if (students.Count == 0)
    {
        Console.WriteLine("Missing data: No students registered yet.");
        return;
    }

    Console.Write("Student Number: ");
    string studentNumber = ReadRequiredString();
    Student? student = students.FirstOrDefault(s =>
        s.StudentNumber.Equals(studentNumber, StringComparison.OrdinalIgnoreCase));

    if (student is null)
    {
        Console.WriteLine("Student not found.");
        return;
    }

    Console.Write("Mark (0-100): ");
    double mark = ReadDouble();

    if (mark < 0 || mark > 100)
    {
        Console.WriteLine("Invalid input: Mark must be between 0 and 100.");
        return;
    }

    student.Marks.Add(mark);
    Console.WriteLine("Mark captured successfully.");
}

static void ViewReports(List<Student> students, List<Lecturer> lecturers, List<Course> courses)
{
    Console.WriteLine("---- Reports ----");

    Console.WriteLine("\nLecturers:");
    if (lecturers.Count == 0)
    {
        Console.WriteLine("No lecturers found.");
    }
    else
    {
        foreach (Lecturer lecturer in lecturers)
        {
            Console.WriteLine(lecturer.GetDetails());
        }
    }

    Console.WriteLine("\nCourses:");
    if (courses.Count == 0)
    {
        Console.WriteLine("No courses found.");
    }
    else
    {
        foreach (Course course in courses)
        {
            Console.WriteLine(course.GetDetails());
        }
    }

    Console.WriteLine("\nStudents:");
    if (students.Count == 0)
    {
        Console.WriteLine("No students found.");
    }
    else
    {
        foreach (Student student in students)
        {
            Console.WriteLine(student.GetDetails());

            try
            {
                // Average can throw if no marks are captured.
                Console.WriteLine($"Average Mark: {CalculateAverage(student.Marks):F2}");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Average Mark: Not available (no marks yet).");
            }
        }
    }
}

static double CalculateAverage(List<double> marks)
{
    // Explicitly throw to demonstrate divide-by-zero handling requirement.
    if (marks.Count == 0)
    {
        throw new DivideByZeroException("Cannot divide by zero marks count.");
    }

    return marks.Sum() / marks.Count;
}

static int ReadPositiveInt()
{
    // Re-prompts until a valid positive integer is entered.
    while (true)
    {
        string? input = Console.ReadLine();

        try
        {
            if (!int.TryParse(input, out int value) || value <= 0)
            {
                throw new FormatException("Please enter a positive whole number.");
            }

            return value;
        }
        catch (FormatException ex)
        {
            Console.WriteLine(ex.Message);
            Console.Write("Try again: ");
        }
    }
}

static double ReadDouble()
{
    // Re-prompts until a valid numeric value is entered.
    while (true)
    {
        string? input = Console.ReadLine();

        try
        {
            if (!double.TryParse(input, out double value))
            {
                throw new FormatException("Please enter a valid number.");
            }

            return value;
        }
        catch (FormatException ex)
        {
            Console.WriteLine(ex.Message);
            Console.Write("Try again: ");
        }
    }
}

static string ReadRequiredString()
{
    // Re-prompts until non-empty text is entered.
    while (true)
    {
        string? input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input))
        {
            return input.Trim();
        }

        Console.Write("Input is required. Try again: ");
    }
}
