using System.Numerics;

namespace _4U_Topic_4_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            Random generator = new Random();

            Random diceRoll = new Random();

            int userMinValue, userMaxValue, randomValue, diceResultOne, diceResultTwo, userDcmlPlace;
            double rdmDblBtwnUserMinMax, userDblMax, userDblMin;
            //Random numbers based on user input

            Console.WriteLine("Enter a minimum value (Whole Numbers Only): ");
            while(!int.TryParse(Console.ReadLine(), out userMinValue))
            {
                Console.WriteLine("Invalid input. Please enter a valid integer for the minimum value: ");
            }
            Console.WriteLine();
            Console.WriteLine("Enter a maximum value (Whole Numbers Only): ");
            while (!int.TryParse(Console.ReadLine(), out userMaxValue) || userMaxValue <= userMinValue)
            {
                Console.WriteLine("Invalid input. Please enter a valid integer for the maximum value that is greater than the minimum value: ");
            }
            Console.WriteLine();
            Console.WriteLine($"Here are 5 random numbers between {userMinValue} and {userMaxValue}:");
            for (int i = 0; i < 5; i++)
            {
                randomValue = generator.Next(userMinValue, (userMaxValue + 1));
                Console.Write($"{randomValue} ");
            }
            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine($"Here are 3 random decimal values between {userMinValue} and {userMaxValue}:");
            for (int i = 0; i < 3; i++)
            {
                rdmDblBtwnUserMinMax = generator.NextDouble() * ((userMaxValue + 0.001) - userMinValue) + userMinValue;
                rdmDblBtwnUserMinMax = Math.Round(rdmDblBtwnUserMinMax, 2);


                Console.Write($"{rdmDblBtwnUserMinMax} ");

            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Press any key to continue");
            Console.ReadLine();
            Console.Clear();

            //Dice Roll Simulation
            Console.WriteLine("Press Enter to roll the dice...");
            Console.ReadLine();            
            diceResultOne = diceRoll.Next(1, 7);
            diceResultTwo = diceRoll.Next(1, 7);
            Console.WriteLine($"You rolled a {diceResultOne} and a {diceResultTwo}. Total: {diceResultOne + diceResultTwo}");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue");
            Console.ReadLine();
            Console.Clear();

            //Challenge - Random double between user defined min and max with user defined decimal places

            Console.WriteLine("Enter a minimum value (Can include decimals): ");
            while (!double.TryParse(Console.ReadLine(), out userDblMin))
            {
                Console.WriteLine("Invalid input. Please enter a valid number for the minimum value: ");
            }
            Console.WriteLine();
            Console.WriteLine("Enter a maximum value (Can include decimals): ");
            while (!double.TryParse(Console.ReadLine(), out userDblMax) || userDblMax <= userDblMin)
            {
                Console.WriteLine("Invalid input. Please enter a valid number for the maximum value that is greater than the minimum value: ");
            }
            Console.WriteLine();
            Console.WriteLine("Enter the number of decimal places (0-15): ");
            while (!int.TryParse(Console.ReadLine(), out userDcmlPlace) || userDcmlPlace < 0 || userDcmlPlace > 15)
            {
                Console.WriteLine("Invalid input. Please enter a valid integer between 0 and 15 for the number of decimal places: ");
            }
            Console.WriteLine();
            Console.WriteLine($"Here are 3 random double values between {userDblMin} and {userDblMax} with {userDcmlPlace} decimal places:");
            Console.WriteLine();
            for (int i = 0; i < 3; i++)
            {
                rdmDblBtwnUserMinMax = generator.NextDouble() * ((userDblMax + (1/(10 * userDcmlPlace))) - userDblMin) + userDblMin;
                rdmDblBtwnUserMinMax = Math.Round(rdmDblBtwnUserMinMax, userDcmlPlace);
                Console.Write($"{rdmDblBtwnUserMinMax} ");
            }

            ////other way to do it
            //rdmDblBtwnUserMinMax = generator.NextDouble() * (userDblMax + Math.Pow(10, userDcmlPlace) - userDblMin) + userDblMin;

        }
    }
}
