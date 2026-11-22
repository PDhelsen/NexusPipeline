using Microsoft.Extensions.DependencyInjection;
using NexusLauncher.Presentation;
using NexusPipeline;
using NexusPipeline.Utils;
using System.Windows;
using System.Windows.Threading;

namespace NexusLauncher
{
	public partial class App : Application
	{
		private Pipeline? _pipeline;

		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			DispatcherUnhandledException += OnException;

			CreatePipeline();
			CreateWindow();
		}

		protected override void OnExit(ExitEventArgs e)
		{
			base.OnExit(e);

			_pipeline?.Dispose();

			DispatcherUnhandledException -= OnException;
		}

		private void OnException(object sender, DispatcherUnhandledExceptionEventArgs e)
		{
			e.Handled = true;
			MessageBox.Show(e.Exception.ToMessage(), "Unhandled exception", MessageBoxButton.OK, MessageBoxImage.Error);
			Shutdown(ExitCode.Error);
		}

		private void CreatePipeline()
		{
			if (_pipeline != null)
			{
				throw new FlowException("Pipeline is already created");
			}

			_pipeline = new Pipeline();

			_pipeline.Services.AddService(typeof(MainWindow), lifetime: ServiceLifetime.Singleton);
			_pipeline.Services.AddService(typeof(SettingWindow), lifetime: ServiceLifetime.Transient);

			_pipeline.Services.AddService(typeof(MainContext), lifetime: ServiceLifetime.Singleton);
			_pipeline.Services.AddService(typeof(RunnerContext), lifetime: ServiceLifetime.Singleton);
			_pipeline.Services.AddService(typeof(CommandContext), lifetime: ServiceLifetime.Singleton);
			_pipeline.Services.AddService(typeof(ConfigurationContext), lifetime: ServiceLifetime.Singleton);
			_pipeline.Services.AddService(typeof(SettingContext), lifetime: ServiceLifetime.Transient);

			_pipeline.Create();
		}

		private void CreateWindow()
		{
			if (_pipeline == null)
			{
				throw new FlowException("Pipeline is not yet created");
			}

			MainWindow = _pipeline.Services.Create<MainWindow>();
			MainWindow.Show();
		}
	}
}
