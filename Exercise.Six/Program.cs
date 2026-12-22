namespace Exercise.Six;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.Write("Enter first number: ");
            var firstNum = int.Parse(Console.ReadLine());
            
            Console.Write("Enter operation: ");
            var operation = Console.ReadLine();
            
            Console.Write("Enter second number: ");
            var secondNum = int.Parse(Console.ReadLine());

            if (operation != "+" || operation != "-" || operation != "*" || operation != "/")
            {
                Console.WriteLine("ERROR: Invalid operation!");
            }
            else
            {
                    switch (operation)
                    {
                        case "+":
                            Console.Write($"Result is: {firstNum + secondNum}");
                            break;
                        case "-":
                            Console.Write($"Result is: {firstNum - secondNum}");
                            break;
                        case "*":
                            Console.Write($"Result is: {firstNum * secondNum}");
                            break;
                        case "/":
                            Console.Write($"Result is: {firstNum / secondNum}");
                            break;
                    }
            }
        }
        catch (FormatException e)
        {
            Console.WriteLine("ERROR: " + e.Message);
        }
        catch (DivideByZeroException e)
        {
            Console.WriteLine("ERROR: " + e.Message);
        }
    }
}