using TmsCore; 

Console.WriteLine("=====================================");
Console.WriteLine("===    TMS CORE MAIN TEST RUN     ===");
Console.WriteLine("=====================================\n");

// ----------------------------------------------------
// ፈተና 1፦ Null-coalescing (የቀድሞው ሲስተም አደጋ ማስተካከያ)
// ----------------------------------------------------
Console.WriteLine("--- Test 1: Null Safety Check ---");
string? region = null; 
region ??= "Addis Ababa"; 
Console.WriteLine($"Region Result: {region}\n");


// ----------------------------------------------------
// ፈተና 2፦ የሪኮርድ (Record) ደህንነት እና እኩልነት መፈተሽ
// ----------------------------------------------------
Console.WriteLine("--- Test 2: Record Immutability & Value Equality ---");
var enrollment = new EnrollmentRecord("STU-001", "CS-401", DateTime.UtcNow);
Console.WriteLine($"Enrollment Created: {enrollment}");

// 'with' በመጠቀም አዲስ ንጹህ ኮፒ መፍጠር
var corrected = enrollment with { CourseCode = "CS-402" };
Console.WriteLine($"Corrected Record:   {corrected}");

var duplicate = new EnrollmentRecord("STU-001", "CS-401", enrollment.EnrolledAt);
Console.WriteLine($"Same data equality Check: {enrollment == duplicate}\n");


// ----------------------------------------------------
// ፈተና 3፦ የኮርስ አቅም (Course Capacity) በ 'field' መፈተሽ
// ----------------------------------------------------
Console.WriteLine("--- Test 3: Course Validation (C# 14 field) ---");
var course = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };
Console.WriteLine($"Course: {course.Title} (Capacity: {course.Capacity})");

try
{
    Console.WriteLine("Attempting to set course capacity to -5...");
    course.Capacity = -5; 
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"[SUCCESSFULLY CAUGHT]: {ex.Message}\n");
}


// ----------------------------------------------------
// ፈተና 4፦ የተማሪ መረጃ (Student Model) ደህንነት መፈተሽ
// ----------------------------------------------------
Console.WriteLine("--- Test 4: Student GPA Validation ---");
var student = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m };
Console.WriteLine($"Student: {student.Name}, GPA: {student.GPA}");

try
{
    Console.WriteLine("Attempting to set student GPA to 5.0m...");
    student.GPA = 5.0m; 
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"[SUCCESSFULLY CAUGHT]: {ex.Message}\n");
}


// ----------------------------------------------------
// ፈተና 5፦ የቅድሙ የ Exercise 2 (የበጀት ስሌት) አጠራር
// ----------------------------------------------------
Console.WriteLine("--- Test 5: External Class Trigger (Exercise 2) ---");
Exercise2.Run();

Console.WriteLine("\n=====================================");
Console.WriteLine("===     ALL TESTS COMPLETED       ===");
Console.WriteLine("=====================================");