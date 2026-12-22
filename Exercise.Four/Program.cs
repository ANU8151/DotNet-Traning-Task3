namespace Exercise.Four;

class Program
{
    static void Main(string[] args)
    {
        // სავარჯიშო №4 — პაროლის შემოწმება
        //
        // მარტივი
        //
        // შექმენით პროგრამა, რომელიც მომხმარებელს სთხოვს პაროლის შეყვანას.
        //
        //     სწორი პაროლია: admin123.
        //
        //     პროგრამამ მომხმარებელს პაროლი უნდა სთხოვოს მანამ, სანამ სწორ პაროლს არ შეიყვანს.
        //
        //     გამოიყენეთ while ციკლი.
        //
        //     დამატებითი პირობა: წარმატებული ავტორიზაციის შემდეგ გამოიტანეთ შეტყობინება:
        //
        // Welcome to the system!
        var adminPass = "admin123";
        var inputPassword = "";
        
        while (inputPassword != adminPass)
        {
            Console.Write("Enter Password: ");
            inputPassword = Console.ReadLine();
            Console.Clear();
        }

        Console.WriteLine("Welcome to the system!");
    }
}