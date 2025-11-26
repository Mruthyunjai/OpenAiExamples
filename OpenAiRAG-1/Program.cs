using Autofac;
using Microsoft.Extensions.Configuration;
using OpenAIExamples;
using OpenAIExamples.Agents;
using OpenAIExamples.Clients;
using OpenAIExamples.Configuration;
using OpenAIExamples.Factories;
using OpenAIExamples.RAG;
using OpenAIExamples.Workflow;

public class Program
{
    public static async Task Main()
    {
        var builder = new ContainerBuilder();

        builder.RegisterModule<AutoFacModule>();


        var container = builder.Build();

        using var scope = container.BeginLifetimeScope();

        var ai = scope.Resolve<IAIClient>();
        var searchClient = scope.Resolve<IAzureSearchClient>();
        var factories = scope.Resolve<IEnumerable<IAgentFactory>>().ToList();

        var writerFactory = factories.OfType<WriterAgentFactory>().FirstOrDefault();
        var editorFactory = factories.OfType<EditorAgentFactory>().FirstOrDefault();
        
        writerFactory.CreateAgent();
        editorFactory.CreateAgent();

        var agents = scope.Resolve<IEnumerable<IAgent>>().ToList();
        var writerAgent = agents.OfType<WriterAgent>().FirstOrDefault();
        var editorAgent = agents.OfType<EditorAgent>().FirstOrDefault();

        var ragService = scope.Resolve<IRAGService>();


        StoryWritingWorkflow.CreateWorkflow(writerAgent, editorAgent);
    }
}