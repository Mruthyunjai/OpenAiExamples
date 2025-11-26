using Azure.Search.Documents.Indexes;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.RAG
{
    internal class VectorDocument
    {
        public string Id { get; set; }          //Unique Id of the chunk
        public string Content { get; set; }     //Chunked Text
        public float[] Embeddings { get; set; } //Actual Embeddings of the chunk
        public string Source { get; set; }      //could be a file name, URL, etc.
        public int ChunkNumber { get; set; }    //for tracking chunk order
    }
}
