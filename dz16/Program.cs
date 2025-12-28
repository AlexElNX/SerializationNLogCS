namespace dz16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Sentences sentences = new Sentences("Hello. TEST TEST TEST. 123ABC. 123abc.");
            Console.WriteLine("Lower: ");
            sentences.ContainsLower();

            Console.WriteLine("\nNumber: ");
            sentences.ContainsNumber();

            Console.WriteLine("\nUpper: ");
            sentences.ContainsUpper();

        }
    }
}
