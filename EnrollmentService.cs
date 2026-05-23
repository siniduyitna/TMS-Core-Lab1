namespace TmsCore;

public class EnrollmentService
{
    public EnrollmentRecord ProcessRegistration(Student? student, Course? course)
    {
        // -----------------------------------------------------------------
        // TODO 1: Guard Clauses (Fail Fast - ገና በሩ ላይ መከላከል)
        // -----------------------------------------------------------------
        
        // 1. ተማሪው መኖሩን ማረጋገጥ
        if (student is null) 
            throw new ArgumentNullException(nameof(student));

        // 2. ኮርሱ መኖሩን ማረጋገጥ
        if (course is null) 
            throw new ArgumentNullException(nameof(course));

        // 3. ኮርሱ አለመሙላቱን ማረጋገጥ (የተመዘገቡት ቁጥር ከኮርሱ አቅም በላይ መሆን የለበትም)
        if (course.EnrolledCount >= course.Capacity)
            throw new InvalidOperationException("System constraint: The course is already full.");

        // -----------------------------------------------------------------
        // TODO 2: Switch Expression (የአካዳሚክ ደረጃን በምቾት መፈተሽ)
        // -----------------------------------------------------------------
        string standing = student.GPA switch
        {
            >= 3.5m => "Honors",
            >= 2.5m => "Good Standing",
            _       => "Academic Warning" // ይህ Fallback arm ነው (ከላይ ባሉት የማይገዛው ሁሉ እዚህ ይወድቃል)
        };

        // ውጤቱን ማተም
        Console.WriteLine($"{student.Name} is in {standing}.");

        // -----------------------------------------------------------------
        // TODO 3: Return a new EnrollmentRecord
        // -----------------------------------------------------------------
        // የምዝገባ መረጃው የማይቀየር (Immutable) ስለሆነ አዲስ በንጽህና ፈጥረን እንመልሳለን
        // ማሳሰቢያ፦ የፓራሜትሮቹ ቅደም ተከተል (StudentId, CourseCode, EnrolledAt) መሆን አለበት
        return new EnrollmentRecord(student.Id, course.Code, DateTime.UtcNow);
    }
}