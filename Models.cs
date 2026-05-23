namespace TmsCore;

// ====================================================
// 1. የምዝገባ መረጃ (Immutable Record)
// ====================================================
public record EnrollmentRecord(string StudentId, string CourseCode, DateTime EnrolledAt);

// ====================================================
// 2. የኮርስ ክላስ (C# 14 'field' validation የተገጠመለት)
// ====================================================
public class Course
{
    public required string Code { get; init; }
    
    public required string Title
    {
        get;
        set => field = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Title cannot be empty or whitespace.", nameof(value));
    }

    public int Capacity
    {
        get;
        set => field = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "System constraint: Capacity must be greater than zero.");
    }

    public int EnrolledCount { get; set; }
}

// ====================================================
// 3. የተማሪ ክላስ 
// ====================================================
public class Student
{
    public required string Id { get; init; }
    
    public required string Name
    {
        get;
        set => field = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Name cannot be empty or whitespace.", nameof(value));
    }

    public int Age
    {
        get;
        set => field = value is >= 16 and <= 100
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Age must be between 16 and 100.");
    }

    public decimal GPA
    {
        get;
        set => field = value is >= 0.0m and <= 4.0m
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "GPA must be between 0.0 and 4.0.");
    }
}

// ====================================================
// 4. የኢንተርፌስ ውል እና አተገባበሩ (Interface Contract)
// ====================================================

// የውሉ ስምሪት፦ ማንኛውም ውጤት የሚሰጠው አካል ርዕስ እና ውጤት ማስለያ ሊኖረው ይገባል
public interface IGradable
{
    string Title { get; }
    decimal CalculateGrade();
}

// ኪውዝ (Quiz) የ IGradable ውልን ተግባራዊ ያደርጋል
public class Quiz : IGradable
{
    public required string Title { get; init; }
    public required int CorrectAnswers { get; init; }
    public required int TotalQuestions { get; init; }

    // የራሱን ውጤት በፐርሰንት ያሰላል
    public decimal CalculateGrade()
    {
        if (TotalQuestions == 0) return 0m;
        return (decimal)CorrectAnswers / TotalQuestions * 100m;
    }
}

// የላብራቶሪ ስራ (LabAssignment) የ IGradable ውልን ተግባራዊ ያደርጋል
public class LabAssignment : IGradable
{
    public required string Title { get; init; }
    public required decimal FunctionalityScore { get; init; }
    public required decimal CodeQualityScore { get; init; }

    // ውጤቱን ሲያሰላ ለስራው (70%) እና ለኮድ ጥራቱ (30%) ክብደት ይሰጣል
    public decimal CalculateGrade()
    {
        return (FunctionalityScore * 0.7m) + (CodeQualityScore * 0.3m);
    }
}