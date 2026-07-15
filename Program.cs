public class Program
{
    public static void Main(string[] args)
    {
        int[] numbers = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10};

        try
        {
            int c = numbers[11];
        }
        catch (System.Exception e)
        {
            Console.WriteLine("An erro occurred: " + e.Message);
        }
    }
}