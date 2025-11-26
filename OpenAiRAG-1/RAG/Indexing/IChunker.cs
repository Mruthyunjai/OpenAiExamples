using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.RAG.Indexing
{
    internal interface IChunker
    {
        IEnumerable<VectorDocument> ChunkDocument(string id, string text, int chunkSize, int overlap);
    }
}
