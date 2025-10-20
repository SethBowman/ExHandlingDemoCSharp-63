namespace ExHandlingDemoCSharp_63;

class Program
{
    static void Main(string[] args)
    {
        var numbers = new int[] { 1, 2, 3, 4, 5, };

        try
        {
            Console.WriteLine(numbers[10]);
        }
        catch (IndexOutOfRangeException e)
        {
            Console.WriteLine($"That was not an index that exists. {e.Message}");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        finally
        {
            //optional
            //happens no matter what
            Console.WriteLine("Finally block");
        }

        Console.WriteLine("Continue on..");

        try
        {
            Console.WriteLine("Give me a number:");
            var repsone = int.Parse(Console.ReadLine());
            Console.WriteLine(repsone);
        }
        catch (FormatException e)
        {
            Console.WriteLine($"That was not a valid number. {e.Message}");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}