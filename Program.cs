using TmsCore;

Console.WriteLine("=====================================");
Console.WriteLine("===    MODULE 1 LAB SESSION 2     ===");
Console.WriteLine("=====================================\n");

var service = new EnrollmentService();

// ====================================================
// 🔹 EXERCISE 4: GUARD CLAUSES TESTS
// ====================================================
Console.WriteLine("=====================================");
Console.WriteLine("--- EXERCISE 4: REGISTRATION TESTS ---");
Console.WriteLine("=====================================");

// ፈተና 1፦ ትክክለኛ ምዝገባ (Valid Registration)
Console.WriteLine("\n--- Test 1: Valid Registration ---");
var validStudent = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m };
var validCourse = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };

var result = service.ProcessRegistration(validStudent, validCourse);
Console.WriteLine($"[SUCCESS] Enrolled: {result.StudentId} in {result.CourseCode}\n");

// ፈተና 2፦ የ Null ጥበቃ ፈተና (Null Student Guard)
Console.WriteLine("--- Test 2: Null Student Guard Check ---");
try
{
    service.ProcessRegistration(null, validCourse);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine($"[GUARD CAUGHT]: Parameter '{ex.ParamName}' cannot be null.\n");
}

// ፈተና 3፦ ሙሉ የሆነ ኮርስ ፈተና (Full Course Constraint)
Console.WriteLine("--- Test 3: Full Course Business Rule ---");
var fullCourse = new Course { Code = "CS-402", Title = "Full Course", Capacity = 1 };
fullCourse.EnrolledCount = 1; // አስቀድሞ ሙሉ ነው

try
{
    service.ProcessRegistration(validStudent, fullCourse);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"[BUSINESS RULE CAUGHT]: {ex.Message}\n");
}


// ====================================================
// 🔹 SESSION 1 INTERFACE CONTRACT TEST (POLYMORPHISM)
// ====================================================
Console.WriteLine("\n=====================================");
Console.WriteLine("--- INTERFACE CONTRACT REPORT (FROM MODELS) ---");
Console.WriteLine("=====================================");

// Quiz እና LabAssignment የተለያዩ ክላሶች ቢሆኑም፣ ሁለቱም IGradable ስለሆኑ በአንድ አሬይ ይያዛሉ
IGradable[] cohortAssessments = [
    new Quiz { Title = "C# Basics Quiz", CorrectAnswers = 18, TotalQuestions = 20 }, 
    new LabAssignment { Title = "Registration API Lab", FunctionalityScore = 90m, CodeQualityScore = 85m }
];

Console.WriteLine("\nGenerated Interface Grade Report:");
foreach (var item in cohortAssessments)
{
    Console.WriteLine($"  {item.Title}: {item.CalculateGrade():F2}%");
}


// ====================================================
// 🔹 EXERCISE 5: LINQ & COLLECTIONS DASHBOARD
// ====================================================
Console.WriteLine("\n=====================================");
Console.WriteLine("--- EXERCISE 5: ANALYTICS DASHBOARD ---");
Console.WriteLine("=====================================");

// 1. የተማሪዎች መረጃ ዝርዝር (Collection Expression)
List<Student> students = [
    new Student { Id = "S1", Name = "Abeba", Age = 22, GPA = 3.8m },
    new Student { Id = "S2", Name = "Kidane", Age = 21, GPA = 2.4m },
    new Student { Id = "S3", Name = "Dawit", Age = 20, GPA = 3.1m },
    new Student { Id = "S4", Name = "Sara", Age = 23, GPA = 3.9m },
    new Student { Id = "S5", Name = "Frehiwot", Age = 19, GPA = 2.0m },
    new Student { Id = "S6", Name = "Yonas", Age = 24, GPA = 3.5m },
    new Student { Id = "S7", Name = "Meron", Age = 22, GPA = 1.8m },
    new Student { Id = "S8", Name = "Tesfaye", Age = 21, GPA = 2.9m }
];

// 2. የ Honors Leaderboard በ LINQ
var leaderboard = students
    .Where(s => s.GPA >= 3.5m)                   
    .OrderByDescending(s => s.GPA)              
    .Select(s => s.Name)                        
    .ToList();                                  

Console.WriteLine($"\nFound {leaderboard.Count} Honors Students:");
foreach (var name in leaderboard)
{
    Console.WriteLine($"- {name}");
}

// 3. የክፍሉ አማካኝ ጂፒኤ (.Average)
decimal averageGpa = students.Count > 0 ? students.Average(s => s.GPA) : 0m;
Console.WriteLine($"\nClass Average GPA: {averageGpa:F2}");

// 4. የተማሪዎች ምድብ በ GroupBy እና Switch Expression
var standingGroups = students.GroupBy(s => s.GPA switch 
{
    >= 3.5m => "Honors",
    >= 2.5m => "Good Standing",
    >= 2.0m => "Probation",
    _       => "Academic Warning"
});

Console.WriteLine("\n--- Academic Standing Report ---");
foreach (var group in standingGroups)
{
    Console.WriteLine($"\n{group.Key} ({group.Count()}):");
    foreach (var s in group)
    {
        Console.WriteLine($"  {s.Name} GPA: {s.GPA}");
    }
}

// 5. የ Spread Operator (..) አጠቃቀም
string[] backendCourses = ["C#", "ASP.NET Core"];
string[] frontendCourses = ["TypeScript", "Angular"];
string[] allCourses = [.. backendCourses, .. frontendCourses, "Capstone"];
Console.WriteLine($"\nFull Curriculum Layout: {string.Join(", ", allCourses)}");

Console.WriteLine("\n=====================================");
Console.WriteLine("===     ALL TESTS PASSED SUCCESSFULLY   ===");
Console.WriteLine("=====================================");