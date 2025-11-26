using Autofac;
using Microsoft.Extensions.Configuration;
using OpenAIExamples.Agents;
using OpenAIExamples.Clients;
using OpenAIExamples.Factories;
using OpenAIExamples.RAG;
using System;
using System.Collections.Generic;
using System.Text;

namespace OpenAIExamples.Configuration
{
    public class AutoFacModule:Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.Register(context =>
            {
                return new ConfigurationBuilder()
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();
            });
            builder.RegisterType<AzureAIClient>().As<IAIClient>().SingleInstance();
            builder.RegisterType<AzureSearchIndexClient>().As<IAzureSearchClient>().SingleInstance();
            builder.RegisterType<WriterAgentFactory>().As<IAgentFactory>().SingleInstance();
            builder.RegisterType<EditorAgentFactory>().As<IAgentFactory>().SingleInstance();
            builder.RegisterType<WriterAgent>().As<IAgent>().SingleInstance();
            builder.RegisterType<EditorAgent>().As<IAgent>().SingleInstance();
            builder.RegisterType<RAGService>().As<IRAGService>().SingleInstance();


        }
    }
}
