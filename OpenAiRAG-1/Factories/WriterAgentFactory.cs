using Microsoft.Agents.AI;
using OpenAI;
using System;
using System.Collections.Generic;
using System.Text;
using Azure.AI.OpenAI;
using OpenAIExamples.Clients;
using OpenAIExamples.Agents;

namespace OpenAIExamples.Factories
{
    internal class WriterAgentFactory : IAgentFactory
    {
        private IAIClient client;

        internal WriterAgentFactory(IAIClient client)
        {
            this.client = client;
        }
        public AIAgent CreateAgent()
        {
            return new WriterAgent(new ChatClientAgent(this.client,new ChatClientAgentOptions
            {
                Name = "Writer Agent",
                Description = "An agent that writes content based on user prompts.",
                SystemPrompt = "You are a creative writer. Generate engaging and original content based on the user's requests."
            }));
        }
    }
}
