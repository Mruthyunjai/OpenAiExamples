using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.Agents
{
    internal interface IAgent
    {
        public Task RunAsync(string text);
    }
}
