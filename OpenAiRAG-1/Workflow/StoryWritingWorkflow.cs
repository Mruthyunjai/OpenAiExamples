using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows

using OpenAIExamples.Agents;

namespace OpenAIExamples.Workflow
{
    internal class StoryWritingWorkflow
    {
        public static Microsoft.Agents.AI.Workflows.Workflow CreateWorkflow(IAgent writerAgent,IAgent editorAgent)
        {
            return AgentWorkflowBuilder.Create()
                .BuildSequence(writerAgent, editorAgent);
        }
    }
}
