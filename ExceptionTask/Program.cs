namespace ExceptionTask;

internal class Program
{
   static void exceptionNumber()
    {
        Console.Write("Enter a numbers:");
        string numbers = Console.ReadLine();
        int[] results = Array.ConvertAll(numbers.Split(','), int.Parse);
        try
        {
            foreach (var item in results)
            {
                if (item == item)
                {
                    Console.WriteLine("The numbers are repeated");
                }   else
                {
                    Console.WriteLine("All numbers are unique");
                }
            }
        } 
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
    static void exceptionString ()
    {
        char[] vowelsChars = ['a', 'e', 'i', 'o', 'u'];
        Console.Write("Enter A String:");
        string input = Console.ReadLine();
        string[] words = input.Split(' ');
        try
        {
            foreach (var item in words)
            {
                foreach (char item1 in vowelsChars)
                {
                    if (item.Contains(item1.ToString()))
                    {
                        Console.WriteLine("This text contains vowels.");
                    }
                    else
                    {
                        Console.WriteLine("This text does not contain vowels.");
                    }
                }
            }
        }
        catch (Exception ex) {

            Console.WriteLine(ex.Message);
        }
    }
    static void Main(string[] args)
    {
        string selection = string.Empty;
        do
        {
            Console.WriteLine("1 - exceptionNumber");
            Console.WriteLine("2 - exceptionString");
            Console.WriteLine("q - quit");
            selection = Console.ReadLine().ToUpper();
            switch (selection)
            { 
            case "1":
                    exceptionNumber();
                    break;
             case "2":
                    exceptionString();
                    break;
             case "Q":
                    Console.WriteLine("Quitting...");
                    break;
             default:
                    Console.WriteLine("Invalid selection.");
                    break;
            }
        } while (selection != "q");
    }
}
