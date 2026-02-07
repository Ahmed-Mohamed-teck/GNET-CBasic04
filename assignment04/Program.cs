using System.Diagnostics;
using System.Text;

namespace assignment04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Ques1
            // (a) it is not efficient because it uses a regular string to store the result of concatenation, which creates a new string object every time.

            // (b)
            //Stopwatch stopwatch01 = Stopwatch.StartNew();

            //StringBuilder productListWithBuilder = new StringBuilder();
            //for (int i = 1; i <= 5000; i++)
            //{
            //    productListWithBuilder.Append($"PROD- {i} ,\n");
            //}
            //stopwatch01.Stop();
            //Console.WriteLine($"Time taken with StringBuilder: {stopwatch01.ElapsedMilliseconds} ms");

            //// (c)
            //Stopwatch stopwatch02 = Stopwatch.StartNew();
            //string productListWithString = "";
            //for (int i = 1; i <= 5000; i++)
            //{
            //    productListWithString += $"PROD- {i} ,\n";
            //}
            //stopwatch02.Stop();
            //Console.WriteLine($"Time taken with string concatenation: {stopwatch02.ElapsedMilliseconds} ms");

            #endregion


            #region Ques02
            //Console.Write("Enter age: ");
            //if (!int.TryParse(Console.ReadLine(), out int age) || age < 0)
            //{
            //    Console.WriteLine("Invalid age entered.");
            //    return;
            //}

            //// ===== Read Day of Week =====
            //Console.Write("Enter day of week (1-7 where 6=Fri, 7=Sat): ");
            //if (!int.TryParse(Console.ReadLine(), out int day) || day < 1 || day > 7)
            //{
            //    Console.WriteLine("Invalid day entered.");
            //    return;
            //}

            //// ===== Read Student ID =====
            //Console.Write("Do you have a valid student ID? (yes/no): ");
            //string studentInput = (Console.ReadLine() ?? "").Trim().ToLower();
            //bool isStudent = studentInput == "yes" || studentInput == "y";

            //// ===== Base Price Calculation (Age Rules) =====
            //decimal basePrice;
            //string ageRule;

            //if (age < 5)
            //{
            //    basePrice = 0;
            //    ageRule = "Age < 5 → Free";
            //}
            //else if (age >= 5 && age <= 12)
            //{
            //    basePrice = 30;
            //    ageRule = "Age 5–12 → 30 LE";
            //}
            //else if (age >= 13 && age <= 59)
            //{
            //    basePrice = 50;
            //    ageRule = "Age 13–59 → 50 LE";
            //}
            //else
            //{
            //    basePrice = 25;
            //    ageRule = "Age 60+ → 25 LE";
            //}

            //// ===== Weekend Surcharge =====
            //bool isWeekend = (day == 6 || day == 7);
            //decimal weekendSurcharge = 0;

            //if (isWeekend && basePrice > 0)
            //    weekendSurcharge = 10;

            //decimal priceAfterWeekend = basePrice + weekendSurcharge;

            //// ===== Student Discount (20% after weekend) =====
            //decimal studentDiscount = 0;

            //if (isStudent && priceAfterWeekend > 0)
            //    studentDiscount = priceAfterWeekend * 0.20m;

            //decimal finalPrice = priceAfterWeekend - studentDiscount;

            //// ===== Output Breakdown =====
            //Console.WriteLine("\n===== Ticket Price Breakdown =====");
            //Console.WriteLine($"Age rule applied: {ageRule}");
            //Console.WriteLine($"Base price: {basePrice} LE");

            //Console.WriteLine(isWeekend
            //    ? $"Weekend surcharge: +{weekendSurcharge} LE"
            //    : "Weekend surcharge: +0 LE");

            //Console.WriteLine(isStudent
            //    ? $"Student discount (20%): -{studentDiscount:F2} LE"
            //    : "Student discount: -0 LE");

            //Console.WriteLine("---------------------------------");
            //Console.WriteLine($"Final price: {finalPrice:F2} LE");
            #endregion


            #region Ques03

            // (a)
            //string fileExtension = ".pdf";
            //string fileType;

            //switch (fileExtension)
            //{
            //    case ".pdf":
            //        fileType = "PDF Document";
            //        break;

            //    case ".docx":
            //    case ".doc":
            //        fileType = "Word Document";
            //        break;

            //    case ".xlsx":
            //    case ".xls":
            //        fileType = "Excel Spreadsheet";
            //        break;

            //    case ".jpg":
            //    case ".png":
            //    case ".gif":
            //        fileType = "Image File";
            //        break;

            //    default:
            //        fileType = "Unknown File Type";
            //        break;
            //}

            // (b)
            //string fileExtension = ".pdf";

            //string fileType = fileExtension switch
            //{
            //    ".pdf" => "PDF Document",

            //    ".docx" or ".doc" => "Word Document",

            //    ".xlsx" or ".xls" => "Excel Spreadsheet",

            //    ".jpg" or ".png" or ".gif" => "Image File",

            //    _ => "Unknown File Type"
            //};

            #endregion


            #region Ques04
            //int temperature = 35;

            //string weatherAdvice =
            //    temperature < 0 ? "Freezing! Stay indoors." :
            //    temperature < 15 ? "Cold. Wear a jacket." :
            //    temperature < 25 ? "Pleasant weather." :
            //    temperature < 35 ? "Warm. Stay hydrated." :
            //                       "Hot! Avoid sun exposure.";

            // Ternary is more concise for simple conditions, while if-else is better for complex logic. In this case, if-else may be more readable due to multiple conditions, but the ternary operator can still be used for a compact solution.
            #endregion


            #region Ques05
            //const int maxAttempts = 5;
            //int attempts = 0;
            //bool isValid;

            //do
            //{
            //    isValid = true;
            //    attempts++;

            //    Console.Write("Enter password: ");
            //    string password = Console.ReadLine();

            //    bool hasUpper = false;
            //    bool hasDigit = false;
            //    bool hasSpace = false;

            //    // Check length
            //    if (password.Length < 8)
            //    {
            //        Console.WriteLine("- Password must be at least 8 characters long.");
            //        isValid = false;
            //    }

            //    // Check characters
            //    foreach (char c in password)
            //    {
            //        if (char.IsUpper(c))
            //            hasUpper = true;

            //        if (char.IsDigit(c))
            //            hasDigit = true;

            //        if (char.IsWhiteSpace(c))
            //            hasSpace = true;
            //    }

            //    if (!hasUpper)
            //    {
            //        Console.WriteLine("- Password must contain at least one uppercase letter.");
            //        isValid = false;
            //    }

            //    if (!hasDigit)
            //    {
            //        Console.WriteLine("- Password must contain at least one digit.");
            //        isValid = false;
            //    }

            //    if (hasSpace)
            //    {
            //        Console.WriteLine("- Password must not contain spaces.");
            //        isValid = false;
            //    }

            //    if (isValid)
            //    {
            //        Console.WriteLine("Password accepted!");
            //        break;
            //    }

            //    if (attempts == maxAttempts)
            //    {
            //        Console.WriteLine("Account locked");
            //        break;
            //    }

            //    Console.WriteLine($"Attempts remaining: {maxAttempts - attempts}");
            //    Console.WriteLine();

            //} while (true);

            #endregion


            #region Ques06
            //int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };

            //// (a) Find and display all failing scores (below 50)
            //Console.WriteLine("Failing scores (below 50):");
            //foreach (int score in scores)
            //{
            //    if (score < 50)
            //    {
            //        Console.WriteLine(score);
            //    }
            //}

            //// (b) Find the first score above 90 and stop searching
            //Console.WriteLine("\nFirst score above 90:");
            //foreach (int score in scores)
            //{
            //    if (score > 90)
            //    {
            //        Console.WriteLine(score);
            //        break; // stop immediately
            //    }
            //}

            //// (c) Calculate class average excluding scores below 40
            //int sum = 0;
            //int count = 0;

            //foreach (int score in scores)
            //{
            //    if (score >= 40) // exclude absent students
            //    {
            //        sum += score;
            //        count++;
            //    }
            //}

            //if (count > 0)
            //{
            //    double average = (double)sum / count;
            //    Console.WriteLine($"\nClass average (excluding < 40): {average:F2}");
            //}

            //// (d) Count students in each grade range
            //int gradeA = 0, gradeB = 0, gradeC = 0, gradeD = 0, gradeF = 0;

            //foreach (int score in scores)
            //{
            //    if (score >= 90)
            //        gradeA++;
            //    else if (score >= 80)
            //        gradeB++;
            //    else if (score >= 70)
            //        gradeC++;
            //    else if (score >= 60)
            //        gradeD++;
            //    else
            //        gradeF++;
            //}

            //Console.WriteLine("\nGrade distribution:");
            //Console.WriteLine($"A (90-100): {gradeA}");
            //Console.WriteLine($"B (80-89): {gradeB}");
            //Console.WriteLine($"C (70-79): {gradeC}");
            //Console.WriteLine($"D (60-69): {gradeD}");
            //Console.WriteLine($"F (Below 60): {gradeF}");
            #endregion
        }
    }
}
