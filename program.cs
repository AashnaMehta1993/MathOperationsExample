using System;

class Program
{
    static void Main(string[] args)
    {
        // Create an instance of MathOperations
        MathOperations mathOps = new MathOperations();

        // Call the method with two numbers
        mathOps.PerformOperation(10, 5);

        // Call the method with named parameters
        mathOps.PerformOperation(firstNumber: 20, secondNumber: 7);
    }
}