using System;

namespace JsonParserListMakerByQueryConsoleApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("Json Parser List Maker By Query Console App");
            Console.WriteLine("=====================================");
            Console.ResetColor();
            Console.WriteLine();
            try
            {
                QueryProcessor queryProcessor = new QueryProcessor();
                //queryProcessor.Process("input.coffee", "output.coffee");
                queryProcessor.Process("local_input.coffee", "local_output.coffee", 1);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("Press any key to exit...");
                Console.ResetColor();
            }
        }
    }
}