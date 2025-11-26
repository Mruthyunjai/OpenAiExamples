using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.RAG.Indexing
{
    internal interface ISearchIndexCreator
    {
        Task EnsureIndexExistsAsync(string indexName);
    }
}
