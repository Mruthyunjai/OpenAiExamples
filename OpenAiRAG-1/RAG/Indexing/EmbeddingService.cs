using Azure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using OpenAIExamples.Clients;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.RAG.Indexing
{
    internal class EmbeddingService : IEmbeddingService
    {
        private readonly IConfiguration configuration;

        public readonly AzureOpenAIClient client;

        public EmbeddingService(IConfiguration configuration, IAIClient client)
        {
            this.configuration = configuration;
            this.client = client.OpenAIClient;
        }
        public async Task<float[]> GetEmbeddingsAsync(string input, CancellationToken token)
        {
            var model = configuration["AI:EmbeddingModel"];
            var embeddingClient = client.GetEmbeddingClient(model);
            var result= await embeddingClient.GenerateEmbeddingsAsync(input, token);
            return result.Data[0].Embedding.ToArray();

        }
    }
}
