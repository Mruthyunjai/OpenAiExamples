using Azure.AI.OpenAI;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.Clients
{
    internal interface IAIClient
    {
        
        AzureOpenAIClient OpenAIClient { get; }
    }
}
