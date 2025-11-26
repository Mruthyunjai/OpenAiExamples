using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.Clients
{
    internal interface IAzureSearchIndexClient
    {
        SearchIndexClient searchIndexClient { get; }
    }
}
