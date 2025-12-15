using System;
namespace Practice_Day2
{
	public class DisplayResult
	{
		public DisplayResult()
		{
			Console.WriteLine("Welcome!Program started");
		}

		public void FindAge()
		{
			int birthyear = 2000;
			int currentyear = 2024;
			int age = currentyear - birthyear;
			Console.WriteLine("Harry's age in 2024 is " + age);
		}

		public void AverageMarks()
		{
			int maths = 94, physics = 95, chemistry = 96;
			double average = (maths + physics + chemistry) / 3.0;
			Console.WriteLine("Sam's average marks in PCM is " + average);
		}

		public void KilometersToMiles()
		{
			double kilometers = 10.8;
			double miles = kilometers / 1.6;
			Console.WriteLine("The distance "+kilometers + "in miles is " + miles);
		}

		public void ProfitAndLoss()
		{
			double profit, profit_percentage;
			double costprice = 129;
			double sellingprice = 191;
			profit = sellingprice - costprice;
			profit_percentage = profit / costprice * 100;
			Console.WriteLine("The cost price is INR " + costprice + " and selling price is INR " + sellingprice + "\n" + "The profit is INR "+profit + " and the profit percentage is "+profit_percentage);

		}

		public void DividePens()
		{
			int totalPens = 14;
			int numberOfStudents = 3;
			double penPerStudent = totalPens / numberOfStudents;
			double remainingPens = totalPens % numberOfStudents;
			Console.WriteLine("The Pen per student is " + penPerStudent + " and the remaining pen not distributed is " + remainingPens);
		}

		public void CourseFeediscount()
		{
			double fee = 125000;
			double discount = 10;
			double discount_amount = fee * discount / 100;
			double finalPay = fee - discount_amount;
			Console.WriteLine("The discount amount is INR " + discount_amount + " and the final discounted fee is INR " + finalPay);
		}

		public void VolumeOfEarth()
		{
			double radiusInKm = 6378;
			double pi = Math.PI;
			double volumeInKm = (4 / 3) * pi * Math.Pow(radiusInKm , 3);
			double volumeInMiles = volumeInKm * Math.Pow(0.621371, 3);
			Console.WriteLine("The volume of earth in cubic kilometers is " + volumeInKm + " and cubic miles is " + volumeInMiles);

		}

		public void ConvertDistance()
		{
			double km;
			Console.Write("Enter distance in km:");
			km = Convert.ToDouble(Console.ReadLine());
			double miles = km / 1.6;
			Console.WriteLine("The total miles is " + miles + " miles for the given " + km + " km");
		}

		public void StudentFee()
		{
			double fee, discountPercent;
			Console.Write("Enter fee : " );
            fee = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter discount percent : " );
			discountPercent = Convert.ToDouble(Console.ReadLine());
			double discountAmount = fee * discountPercent / 100;
			double finalFee = fee - discountAmount;
			Console.WriteLine("The discount amount is INR " + discountAmount + " and final discounted fee is INR " + finalFee);
        }

		public void HeightConversion()
		{
            Console.Write("Enter height in centimeters: ");
            double heightCm = Convert.ToDouble(Console.ReadLine());
            double totalInches = heightCm / 2.54;
            int feet = (int)(totalInches / 12);
            double inches = totalInches % 12;
            Console.WriteLine(
                "Your Height in cm is " + heightCm + " while in feet is " + feet +" and inches is " + inches);
        }

		public void BasicCalculator()
		{
			Console.Write("Enter the first number :");
			double number1 = Convert.ToDouble(Console.ReadLine());
			Console.Write("Enter the second number :");
			double number2 = Convert.ToDouble(Console.ReadLine());
            double addition = number1 + number2;
            double subtraction = number1 - number2;
            double multiplication = number1 * number2;
            double division = number1 / number2;
			Console.WriteLine(
            "The addition, subtraction, multiplication and division value of 2 numbers " +number1 + " and " + number2 + " is " +addition + ", " + subtraction + ", " +multiplication + ", and " + division);
        }

		public void AreaOfTriangle()
		{
            Console.Write("Enter base in inches: ");
            double baseValue = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter height in inches: ");
            double height = Convert.ToDouble(Console.ReadLine());
            double areaInSquareInches = 0.5 * baseValue * height;
            double areaInSquareCm = areaInSquareInches * 6.4516;
            Console.WriteLine("The area of triangle in square inches is " + areaInSquareInches +" and in square centimeters is " + areaInSquareCm);
        }

		public void SquareSide()
		{
            Console.Write("Enter perimeter of the square: ");
            double perimeter = Convert.ToDouble(Console.ReadLine());
            double side = perimeter / 4;
            Console.WriteLine("The length of the side is " + side + " whose perimeter is " + perimeter );

        }

		public void FeetConversion()
		{
            Console.Write("Enter distance in feet: ");
            double distanceInFeet = Convert.ToDouble(Console.ReadLine());
            double yards = distanceInFeet / 3;
            double miles = yards / 1760;
            Console.WriteLine( "The distance in yards is " + yards + " and in miles is " + miles);

        }

		public void PurchasePrice()
		{
            Console.Write("Enter unit price: ");
            double unitPrice = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());
            double totalPrice = unitPrice * quantity;
            Console.WriteLine( "The total purchase price is INR " + totalPrice +" if the quantity " + quantity + " and unit price is INR " + unitPrice);

        }

		public void Handshakes()
		{
            Console.Write("Enter number of students: ");
            int numberOfStudents = Convert.ToInt32(Console.ReadLine());
            int handshakes = (numberOfStudents * (numberOfStudents - 1)) / 2;
            Console.WriteLine("The maximum number of possible handshakes is " + handshakes);
        }


    }
}

