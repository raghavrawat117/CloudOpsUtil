using Newtonsoft.Json;
namespace JsonParserListMakerByQueryConsoleApp
{
    public class QueryType1Processor : IQueryProcessor
    {
        public List<string> Execute(dynamic records)
        {
            List<string> ans = new List<string>();
            // Implementation for Query Type 1
            foreach (var record in records)
            {
                // Deserialize nested JSON string
                dynamic data = JsonConvert.DeserializeObject<dynamic>((string)record.data);
                
                // // DEBUG
                // Console.WriteLine(data.EventData.InvoiceId);

                string invoiceId = data.EventData.InvoiceId;
                string id = data.Id;
                string payload = data.ToString();
                string toAdd = $"InvoiceId: {invoiceId}, Id: {id}, Payload: {payload}".ToSingleLine();
                ans.Add(toAdd);
            }
            return ans;
        }

    }
}