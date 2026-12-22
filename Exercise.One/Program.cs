namespace Exercise.One;

class Program
{
    static void Main(string[] args)
    {
        for (int i = 0; i < 100; i++)
        {
            Console.WriteLine(i+1);
        }

        for (int i = 0; i < 100; i++)
        {
            if (i % 2 ==0 )
            {
                Console.WriteLine("EVEN: " + i);
            }
        }
        
        for (int i = 0; i < 100; i++)
        {
            if (i % 2 != 0 )
            {
                Console.WriteLine("ODD:" + i);
            }
        }
        
        for (int i = 100; i > 0; i--)
        {
            Console.WriteLine( i);
        }
    }
}