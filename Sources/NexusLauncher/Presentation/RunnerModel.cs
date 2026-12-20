using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusLauncher.Misc;
using NexusPipeline.Configuration;
using NexusPipeline.Services;
using System.Collections.ObjectModel;

namespace NexusLauncher.Presentation
{
	public struct LogEntry
	{
		public string Message { get; set; }
		public LogLevel Level { get; set; }
	}

	public partial class RunnerModel : PipelineFacade
	{
		public ObservableCollection<LogEntry> Logs { get; } = new();
		[ObservableProperty] private string _running = string.Empty;

		protected override IRelayCommand[] RelayCommands => new IRelayCommand[]
		{
			CancelCommand
		};

		private readonly ILogger _logger;

		public RunnerModel(IRunner runner, IConfigurations configurations, ILogger logger) : base(runner, configurations)
		{
			_logger = logger;

			_logger.OnLog += OnLog;

			Repaint();
		}

		public override void Dispose()
		{
			_logger.OnLog -= OnLog;

			base.Dispose();
		}

		private void OnLog(string message, LogLevel style) => Print(message, style);

		[RelayCommand(CanExecute = nameof(IsRunning))]
		private void Cancel()
		{
			_runner.Cancel();
		}

		[RelayCommand]
		private void Clear()
		{
			Logs.Clear();
		}

		protected override void Repaint()
		{
			Running = string.Join(" - ", _runner.Running.Select(c => c?.Commandlet ?? string.Empty));
			base.Repaint();
		}

		private void Print(string message, LogLevel style)
		{
			App.Current.Dispatcher.Invoke(() =>
			{
				Logs.Add(new LogEntry
				{
					Message = message,
					Level = style
				});
			});
		}
	}
}
