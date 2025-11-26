using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.RAG.Indexing
{
    internal interface IDocumentLoader
    {
        Task<IEnumerable<(string id, string text, string source)>> LoadDocumentsAsync(CancellationToken token);
    }
}
