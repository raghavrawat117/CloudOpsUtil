using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace JsonParserListMakerByQueryConsoleApp
{
    public interface IQueryProcessor
    {
        List<string> Execute(dynamic records);
    }
}