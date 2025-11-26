using Azure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.Clients
{
    internal class AzureAIClient : IAIClient
    {
        private IConfiguration configuration;
        public AzureOpenAIClient OpenAIClient { get; }

        public AzureAIClient(IConfiguration configuration)
        {
            this.configuration = configuration;
            OpenAIClient = new AzureOpenAIClient(
                new Uri(this.configuration["AzureOpenAI:Endpoint"]),
                this.configuration["AzureOpenAI:ApiKey"]
                );
        }

    }
}
