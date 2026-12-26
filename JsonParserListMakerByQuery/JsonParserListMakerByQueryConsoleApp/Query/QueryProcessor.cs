using System;
using Newtonsoft.Json;

namespace JsonParserListMakerByQueryConsoleApp
{
    public class QueryProcessor
    {
        public void Process(string inputFileName, string outputFileName, int queryType)
        {
            try
            {
                FileHelper fileHelper = new FileHelper();
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine($"Processing input file: {inputFileName}");

                Console.ForegroundColor = ConsoleColor.Cyan;
                // Step 1 : Read the input file and convert it to a JSON array
                string jsonArray = fileHelper.ReadLinedJsonsAsArray(inputFileName);
                
                // // For debug
                // Console.WriteLine(jsonArray);

                // Step 2 : Deserialize the JSON array into a list of objects
                dynamic records = JsonConvert.DeserializeObject<dynamic>(jsonArray);
                
                // Step 3: Get query processor from factory
                IQueryProcessor processor = QueryFactory.Create(queryType);

                // Step 4: Execute query
                List<string> results = processor.Execute(records);

                foreach (var result in results)
                {
                    Console.WriteLine(result);
                }

                // Step 5: Write results to output file it checks if the file exists and is empty, if not it will fail.
                fileHelper.WriteResultsToTxt(outputFileName, results);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Processing completed successfully. Results saved to: {outputFileName}");
                
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Processing failed with Error: {ex.Message}");
            }
            finally
            {
                Console.ResetColor();
            }
        }
        
    }
    
}

/*
    namespace JsonParserListMakerByQueryConsoleApp
    {
        public class QueryType
        {
        
        }
    }

*/