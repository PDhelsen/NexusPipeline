using Microsoft.Extensions.DependencyInjection;
using NexusPipeline.Commands;
using NexusPipeline.Services;
using NexusPipeline.Utils;
using System.Reflection;

namespace NexusPipeline.Pipeline
{
	public sealed class Pipeline : IDisposable
	{
		public ServicesRegistry Services { get; }

		public Pipeline()
		{
			Services = new ServicesRegistry();
		}

		public void Dispose()
		{
			Services.Dispose();
		}

		public void Run()
		{
			var assemblies = new Assembly[] {
				Assembly.GetExecutingAssembly(),
				Assembly.GetEntryAssembly()!
			};

			foreach (var assembly in assemblies)
			{
				Services.AddServices(assembly);
			}

			Services.AddSingleton(this);
			Services.Build();
		}

		public async Task<PipelineResult> Execute(string[] args, CancellationToken token = default)
		{
			PipelineContext context = new PipelineContext(token);

			try
			{
				context.CheckCancellation();

				if (args == null || args.Length == 0)
				{
					context.RecordMessage("Skip execution because no command were requested");
					return context.BuildResult();
				}

				await Task.Delay(1000, token);

				context.UpdateStatus(result.Status);
			}
			catch (QuitException exception)
			{
				context.UpdateStatus(Status.Quitted, exception.ExitCode);
				context.RecordMessage(exception.ToMessage());
			}
			catch (OperationCanceledException exception)
			{
				context.UpdateStatus(Status.Cancelled);
				context.RecordMessage(exception.ToMessage());
			}
			catch (Exception exception)
			{
				context.UpdateStatus(Status.Failed);
				context.RecordMessage(exception.ToMessage());
			}

			return context.BuildResult();
		}

		public T Create<T>(params object[] args) where T : notnull
		{
			return Create<T>(typeof(T), args);
		}

		public T Create<T>(Type type, params object[] args) where T : notnull
		{
			return (T)ActivatorUtilities.CreateInstance(Services.Provider, type, args);
		}
	}
}
