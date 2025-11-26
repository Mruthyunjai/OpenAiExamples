using Azure.Storage.Blobs;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.RAG.Indexing
{
    internal class DocumentLoader : IDocumentLoader
    {
        private readonly IConfiguration configuration;

        public DocumentLoader(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public async Task<IEnumerable<(string id, string text, string source)>> LoadDocumentsAsync(CancellationToken token)
        {
            BlobContainerClient blobContainerClient = new BlobContainerClient(configuration["AzureBlobStorage:ConnectionString"], configuration["AzureBlobStorage:ContainerName"]);
            List<(string id, string text, string source)> documents = new();
            await foreach (var blobitem in blobContainerClient.GetBlobsAsync())
            {
                var blobClient = blobContainerClient.GetBlobClient(blobitem.Name);
                var info = await blobClient.DownloadContentAsync(token);
                var content = info.Value.Content.ToString();
                documents.Add((blobitem.Name, content, blobitem.Name));
            }
            return documents;
        }
    }
}
