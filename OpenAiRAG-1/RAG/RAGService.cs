using Microsoft.Extensions.Configuration;
using OpenAIExamples.Clients;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.RAG
{
    internal class RAGService : IRAGService
    {
        public IAIClient AIClient { get; }

        private readonly IAzureSearchClient searchClient;

        public RAGService(IAIClient client,IConfiguration configuration,IAzureSearchClient searchClient)
        {
            this.AIClient = client;
            this.searchClient = searchClient;
        }

        public Task IndexDocumentAsync(string content, string source)
        {
            searchClient
        }

        public Task<List<VectorDocument>> RetrieveDocumentsAsync(string query, int topK)
        {
            throw new NotImplementedException();
        }

        public string BuildAugumentedPrompt(string question, List<VectorDocument> chunks)
        {
            throw new NotImplementedException();
        }
    }
}
