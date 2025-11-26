using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.RAG.Indexing
{
    internal class Chunker : IChunker
    {
        private readonly IConfiguration configuration;

        public Chunker(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public IEnumerable<VectorDocument> ChunkDocument(string id, string text, int chunkSize=1000, int overlap=200)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                yield break;
            }
            int chunkNumber = 0;
            int position = 0;

            while (position < text.Length)
            {
                int length = Math.Min(chunkSize, text.Length - position);
                string chunk = text.Substring(position, length);
                yield return new VectorDocument
                {
                    Id = $"{id}_chunk_{chunkNumber}",
                    Content = chunk,
                    ChunkNumber = chunkNumber
                };
                chunkNumber++;
                position += chunkSize - overlap;
            }
        }
    }
}
