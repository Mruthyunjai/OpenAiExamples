using Microsoft.Agents.AI;
using OpenAIExamples.Agents;
using OpenAIExamples.Clients;

namespace OpenAIExamples.Factories
{
    internal class EditorAgentFactory:IAgentFactory
    {
        private IAIClient client;

        internal EditorAgentFactory(IAIClient client)
        {
            this.client = client;
        }

        public AIAgent CreateAgent()
        {
            return new EditorAgent(new ChatClientAgent(client, new ChatClientAgentOptions
            {
                Name = "Editor Agent",
                Description = "An AI agent that can edit and improve text",
                SystemPrompt = "you are creative editor. Enhance the story, edit and improve text including but not limited to checking the grammer and respond on user instructions.",
            }));
        }
    }
}
