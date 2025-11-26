using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.Clients
{
    internal class AzureSearchIndexClient : IAzureSearchIndexClient
    {
        public SearchIndexClient searchIndexClient { get; }

        public AzureSearchIndexClient(IConfiguration configuration)
        {
            searchIndexClient = new SearchIndexClient(
                new Uri(configuration["AzureSearch:Endpoint"]),
                configuration["AzureSearch:IndexName"],
                new Azure.AzureKeyCredential(configuration["AzureSearch:ApiKey"]));
        }



    }
}
