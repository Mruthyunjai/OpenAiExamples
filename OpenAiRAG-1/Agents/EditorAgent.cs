using Microsoft.Agents.AI;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.Agents
{
    internal class EditorAgent:IAgent
    {
        private ChatClientAgent editorAgent;

        public EditorAgent(ChatClientAgent editorAgent)
        {
            this.editorAgent = editorAgent;
        }

        public async Task RunAsync(string text)
        {
           await editorAgent.RunAsync(text);
        }
    }
}
