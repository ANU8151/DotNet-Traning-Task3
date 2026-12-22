namespace Exercise.Five;

class Program
{
    static void Main(string[] args)
    {
        // საშუალო
        //
        // შექმენით პროგრამა, რომელშიც წინასწარ განსაზღვრული იქნება საიდუმლო რიცხვი, მაგალითად 25.
        //
        //     მომხმარებელმა უნდა გამოიცნოს ეს რიცხვი.
        //
        //     პროგრამამ უნდა შეამოწმოს:
        //
        //     · თუ შეყვანილი რიცხვი მეტია საიდუმლო რიცხვზე — დაბეჭდოს Too high!.
        //
        //     · თუ ნაკლებია — დაბეჭდოს Too low!.
        //
        //     · თუ სწორია — დაბეჭდოს Correct!.
        //
        // გამოიყენეთ do while ციკლი.

        var secretNumber = 77;
        var inputNumber = 0;
        
        do
        {
            Console.Write("Please enter a number: ");
            inputNumber = int.Parse(Console.ReadLine());
            if (inputNumber > secretNumber)
            {
                Console.WriteLine("Too high!");
            }
            else if(inputNumber < secretNumber)
            {
                Console.WriteLine("Too low!");
            } else
            {
                Console.WriteLine("Correct!");
            }
                
        } while(secretNumber != inputNumber);
    }
}