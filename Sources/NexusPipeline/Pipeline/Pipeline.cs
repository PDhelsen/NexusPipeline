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
			Services.AddSingleton(this);
			Services.AddServices(Assembly.GetExecutingAssembly());
			Services.AddServices(Assembly.GetEntryAssembly()!);

			Services.Build();
		}

		public T Create<T>(params object[] args) where T : notnull
		{
			return ActivatorUtilities.CreateInstance<T>(Services.Provider, args);
		}

		public async Task<PipelineResult> Execute(string[] args, CancellationToken token = default)
		{
			try
			{
				token.ThrowIfCancellationRequested();
				if (string.Join(" ", args) == "exit")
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
