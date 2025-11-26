using OpenAIExamples.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.RAG.Indexing
{
    
    internal interface IVectorSource
    {
        Task InsertAsync(VectorDocument document);
        Task<PaginatedResult<VectorDocument>> SearchAsync(float[] embedding, int topK, string? continuationToken = null);
        Task<int> DeleteAsync(string id);
    }
}
