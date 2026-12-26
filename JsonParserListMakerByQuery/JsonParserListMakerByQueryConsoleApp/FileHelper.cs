using System.Text;

namespace JsonParserListMakerByQueryConsoleApp
{
    public class FileHelper
    {
        public string ReadLinedJsonsAsArray(string fileName)
        {
            string filePath = Path.Combine(MyENV.InputFolderPath, fileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException("Input file not found.", filePath);

            StringBuilder stringBuilder = new StringBuilder(1024 * 64);

            stringBuilder.Append('[');

            using (FileStream fileStream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 65536,
                options: FileOptions.SequentialScan))
            using (StreamReader reader = new StreamReader(
                fileStream,
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: true,
                bufferSize: 65536))
            {
                string? line;
                bool isFirst = true;

                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    if (!isFirst)
                        stringBuilder.Append(',');

                    stringBuilder.Append(line);

                    isFirst = false;
                }
            }

            stringBuilder.Append(']');

            return stringBuilder.ToString();
        }

        public void WriteResultsToTxt(string outputFileName, List<string> results)
        {
            string outputPath = Path.Combine(
                MyENV.OutputFolderPath,
                outputFileName);

            // Step 1: Validate file existence
            if (!File.Exists(outputPath))
            {
                throw new FileNotFoundException(
                    $"Output file does not exist: {outputPath}",
                    outputPath);
            }

            // Step 2: Open only if the file exists and is empty
            using var fileStream = new FileStream(
                outputPath,
                FileMode.Open,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 65536);

            if (fileStream.Length > 0)
            {
                throw new InvalidOperationException(
                    $"Output file already contains data: {outputPath}");
            }

            // Step 3: Write results without additional formatting
            using var writer = new StreamWriter(
                fileStream,
                new UTF8Encoding(false),
                bufferSize: 65536);

            foreach (string result in results)
            {
                writer.WriteLine(result);
            }
        }
    }
}