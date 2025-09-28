using System.ComponentModel.Design;

CalculatorApp();

void CalculatorApp()
{
    int firstNumber = 0;
    int secondNumber = 0;
    int result = 0;
    int choice = 0;

    Console.WriteLine("Type in the first number");
     firstNumber = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("Type in the second number");
     secondNumber = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("Choose an option from the following list:");
    Console.WriteLine("1 - Add");
    Console.WriteLine("2 - Subtract");
    Console.WriteLine("3 - Divide");
    Console.WriteLine("4 - Multiply");

    choice = Convert.ToInt32(Console.ReadLine());
    if (choice == 1)
    {
        result = firstNumber + secondNumber;
        Console.WriteLine("Adding {0} and {1} equals {2}", firstNumber, secondNumber, result);

    }
    else if (choice == 2)
    {
        result = firstNumber - secondNumber;
        Console.WriteLine($"Subtracting {firstNumber} with {secondNumber} equals {result}");
    }
    else if (choice == 3)
    {
        result = firstNumber / secondNumber;
        Console.WriteLine("Dividing {0} by {1} equals {2}", firstNumber, secondNumber, result);
    }
    else if (choice == 4)
    {
        result = firstNumber * secondNumber;
        Console.WriteLine("Multiplying {0} by {1} equals {2}", firstNumber, secondNumber, result);
    }
    else
    {
        Console.WriteLine("You did not enter a valid number between 1-4");
    }
} 