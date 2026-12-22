namespace Exercise.Seven;

class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 10, 25, 30, 45, 50, 65, 70 };

        int sum = 0;
        int max = numbers[0];
        int min = numbers[0];
        int evenCount = 0;

        foreach (var number in numbers)
        {
            sum += number;

            if (number > max)
                max = number;

            if (number < min)
                min = number;

            if (number % 2 == 0)
                evenCount++;
        }

        Console.WriteLine("Number sum is: " + sum);
        Console.WriteLine("Max number is: " + max);
        Console.WriteLine("Min number is: " + min);
        Console.WriteLine("Even count is: " + evenCount);
    }
}