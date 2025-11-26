using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.RAG
{
    internal interface IRAGService
    {
        public Task IndexDocumentAsync(string content, string source);
        public Task<List<VectorDocument>> RetrieveDocumentsAsync(string query, int topK);
        public string BuildAugumentedPrompt(string question,List<VectorDocument> chunks);
    }
}
