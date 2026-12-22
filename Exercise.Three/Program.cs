namespace Exercise.Three;

class Program
{
    static void Main(string[] args)
    {
        //     · თითოეულ სტუდენტს მიანიჭეთ ნომერი.
        
        string[] students =
        {
            "Nika",
            "Giorgi",
            "Ana",
            "Mariam",
            "Luka",
            "Nino"
        };
        
        int studentNumber = 1;
        foreach (var student in students)
        {
            Console.WriteLine($"Student N{studentNumber} : {student}");
            studentNumber++;
        }

        Console.WriteLine("Students count is :" + students.Length);
        
        
        foreach (var student in students)
        {
            if (student.Length > 4)
            {
                Console.WriteLine($"{student} is more than 4 letters");
            }
        }
    }
}