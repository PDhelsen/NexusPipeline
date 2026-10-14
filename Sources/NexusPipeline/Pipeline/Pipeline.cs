using NexusPipeline.Uitls;
using NexusPipeline.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace NexusPipeline.Pipeline
{
	public enum PipelineStatus
	{
		Succeeded, Failed, Cancelled
	}

	public readonly record struct PipelineResult(
		PipelineStatus Status = PipelineStatus.Succeeded,
		int ExitCode = Constants.ExitCodeSuccess,
		bool Terminate = false,
		string? Message = null
	);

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

			Services.AddSingleton(this);
			foreach (var assembly in assemblies)
			{
				Services.AddServices(assembly);
			}

			Services.Build();
		}

		public T Create<T>(params object[] args) where T : notnull
		{
			return Create<T>(typeof(T), args);
		}

		public T Create<T>(Type type, params object[] args) where T : notnull
		{
			return (T)ActivatorUtilities.CreateInstance(Services.Provider, type, args);
		}

		public async Task<PipelineResult> Execute(string[] args, CancellationToken token = default)
		{
			try
			{
				if (args == null || args.Length == 0)
				{
					return new PipelineResult(PipelineStatus.Succeeded, Constants.ExitCodeSuccess, false, "Skip execution because no command were requested");
				}

				token.ThrowIfCancellationRequested();
				if (args[0] == "exit")
				{
					throw new QuitException();
				}

				await Task.Delay(1000, token);

				return new PipelineResult(PipelineStatus.Succeeded);
			}
			catch (QuitException exception)
			{
				PipelineStatus status = exception.ExitCode == Constants.ExitCodeSuccess ?
					PipelineStatus.Succeeded : PipelineStatus.Failed;
				return new PipelineResult(status, exception.ExitCode, true, exception.Message);
			}
			catch (OperationCanceledException exception)
			{
				return new PipelineResult(PipelineStatus.Cancelled, Constants.ExitCodeCancel, true, exception.Message);
			}
			catch (Exception exception)
			{
				return new PipelineResult(PipelineStatus.Failed, Constants.ExitCodeError, true, exception.ToString());
			}
		}
	}
}
