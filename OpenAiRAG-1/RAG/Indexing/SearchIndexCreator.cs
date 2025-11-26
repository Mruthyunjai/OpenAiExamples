using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;
using OpenAIExamples.Clients;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.RAG.Indexing
{
    internal class SearchIndexCreator : ISearchIndexCreator
    {
        private readonly SearchIndexClient searchIndexClient;

        public SearchIndexCreator(IAzureSearchIndexClient searchIndexClientService)
        {
            searchIndexClient = searchIndexClientService.searchIndexClient;
        }
        public async Task EnsureIndexExistsAsync(string indexName)
        {
            try
            {
                var index = await searchIndexClient.GetIndexAsync(indexName);
                return;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                // Index does not exist, create it
            }

            var index = new SearchIndex(indexName)
            {
                Fields =
                {
                    new SimpleField("id", SearchFieldDataType.String) { IsKey = true, IsFilterable = true },
                    new SearchableField("text") { IsFilterable = false, IsSortable = false, IsFacetable = false },
                    new SimpleField("source", SearchFieldDataType.String) { IsFilterable = true, IsSortable = false, IsFacetable = false },
                    new SearchableField("embedding", SearchFieldDataType.Collection(SearchFieldDataType.Single)) { IsFilterable = false, IsSortable = false, IsFacetable = false }
                }
            };
        }
    }
}
