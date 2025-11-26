using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.RAG.Indexing
{
    internal interface IEmbeddingService
    {
        Task<float[]> GetEmbeddingsAsync(string input, CancellationToken token);
    }
}
