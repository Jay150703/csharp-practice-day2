using System;
using Practice_Day2;

class Program
{
    public static void Main(string[] args)
    {
        DisplayResult result = new DisplayResult();
        int choice;

        Console.WriteLine("==== Practice Day 2 Menu ====");
        Console.WriteLine("1. Find Age");
        Console.WriteLine("2. Average Marks");
        Console.WriteLine("3. Kilometers to Miles");
        Console.WriteLine("4. Profit and Loss");
        Console.WriteLine("5. Divide Pens");
        Console.WriteLine("6. Course Fee Discount");
        Console.WriteLine("7. Volume of Earth");
        Console.WriteLine("8. Convert Distance (Km to Miles)");
        Console.WriteLine("9. Student Fee (User Input)");
        Console.WriteLine("10. Height Conversion");
        Console.WriteLine("11. Basic Calculator");
        Console.WriteLine("12. Area of Triangle");
        Console.WriteLine("13. Square Side from Perimeter");
        Console.WriteLine("14. Feet Conversion");
        Console.WriteLine("15. Purchase Price");
        Console.WriteLine("16. Handshakes");
        Console.WriteLine("0. Exit");

        Console.Write("Enter your choice: ");
        choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                result.FindAge();
                break;

            case 2:
                result.AverageMarks();
                break;

            case 3:
                result.KilometersToMiles();
                break;

            case 4:
                result.ProfitAndLoss();
                break;

            case 5:
                result.DividePens();
                break;

            case 6:
                result.CourseFeediscount();
                break;

            case 7:
                result.VolumeOfEarth();
                break;

            case 8:
                result.ConvertDistance();
                break;

            case 9:
                result.StudentFee();
                break;

            case 10:
                result.HeightConversion();
                break;

            case 11:
                result.BasicCalculator();
                break;

            case 12:
                result.AreaOfTriangle();
                break;

            case 13:
                result.SquareSide();
                break;

            case 14:
                result.FeetConversion();
                break;

            case 15:
                result.PurchasePrice();
                break;

            case 16:
                result.Handshakes();
                break;

            case 0:
                Console.WriteLine("Exiting program...");
                break;

            default:
                Console.WriteLine("Invalid choice! Please try again.");
                break;
        }
    }
}
