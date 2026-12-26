using Newtonsoft.Json.Linq;
using System.Collections.Generic;


namespace JsonParserListMakerByQueryConsoleApp
{
     
    public static class QueryFactory
    {
        public static IQueryProcessor Create(int queryType)
        {
            return queryType switch
            {
                1 => new QueryType1Processor(),

                // Future implementations
                // 2 => new QueryType2Processor(),
                // 3 => new QueryType3Processor(),

                _ => throw new NotSupportedException(
                $"Query Type {queryType} is not supported.")
            };
        }
    }
}