namespace TmsCore;

public static class Exercise2
{
    public static void Run()
    {
        // 1. የደሞዝ/እርዳታ መጠን በአንድ ተማሪ (Exact base-10 decimal)
        decimal grantPerStudentFixed = 1999.99m;

        // 2. አጠቃላይ የተማሪዎች ብዛት (ዲጂት ሴፓሬተርን በመጠቀም)
        decimal totalStudentsFixed = 100_000m;

        // 3. አጠቃላይ የተመደበው በጀት ስሌት
        decimal totalBudgetFixed = grantPerStudentFixed * totalStudentsFixed;

        // 4. ውጤቱን በኮንሶል ላይ ማሳየት
        Console.WriteLine($"Total budget (decimal): {totalBudgetFixed}");
    }
}