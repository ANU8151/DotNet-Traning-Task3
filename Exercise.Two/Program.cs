namespace Exercise.Two;

class Program
{
    static void Main(string[] args)
    {
        // მარტივი
        //
        //     მომხმარებელს შეაყვანინეთ რიცხვი N.
        //
        //     პროგრამამ უნდა გამოთვალოს 1-დან N-მდე არსებული ყველა რიცხვის ჯამი.
        //
        //     მაგალითი:
        //
        // Input: 5
        //
        // Output: 15
        //
        //
        // ახსნა: 1 + 2 + 3 + 4 + 5 = 15
        //
        // გამოიყენეთ for ციკლი
        Console.Write("Eneter number: ");
        int input  =  int.Parse(Console.ReadLine());
        
        int result = 0;

        for (int i = 0; i < input; i++)
        {
            result += i+1;
        }

        Console.WriteLine(result);
    }
}