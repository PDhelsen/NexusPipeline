using NexusLauncher.Adapter;
using NexusLauncher.Presentation;
using NexusPipeline.Pipeline;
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

			DispatcherUnhandledException += HandleException;

			_pipeline = new Pipeline();
			_pipeline.Run();

			var executor = _pipeline.Services.Create<OperationExecutor>();
			var window = _pipeline.Services.Create<MainWindow>(executor);

			window.Show();
		}

		protected override void OnExit(ExitEventArgs e)
		{
			base.OnExit(e);

			_pipeline?.Dispose();

			DispatcherUnhandledException -= HandleException;
		}

		private void HandleException(object sender, DispatcherUnhandledExceptionEventArgs e)
		{
			e.Handled = true;
			MessageBox.Show(e.Exception.ToString(), "Unhandled exception", MessageBoxButton.OK, MessageBoxImage.Error);
			Shutdown(ExitCode.Error);
		}
	}
}
