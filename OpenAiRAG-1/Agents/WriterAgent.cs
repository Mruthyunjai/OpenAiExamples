using Microsoft.Agents.AI;
using OpenAIExamples.Factories;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.Agents
{
    internal class WriterAgent:IAgent
    {
        private readonly ChatClientAgent writerAgent;

        internal WriterAgent(ChatClientAgent writerAgent)
        {
            this.writerAgent = writerAgent;
        }

        public async Task RunAsync(string text)
        {
            await writerAgent.RunAsync(text);
        }
    }
}
