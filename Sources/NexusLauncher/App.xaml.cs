using NexusLauncher.Adapter;
using NexusLauncher.Presentation;
using NexusPipeline;
using System.Windows;
using System.Windows.Threading;

namespace NexusLauncher
{
	public partial class App : Application
	{
		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			DispatcherUnhandledException += HandleException;

			OperationExecutor executor = new OperationExecutor();
			MainWindow window = new MainWindow(executor);

			window.Show();
		}

		protected override void OnExit(ExitEventArgs e)
		{
			base.OnExit(e);

			DispatcherUnhandledException -= HandleException;
		}

		private void HandleException(object sender, DispatcherUnhandledExceptionEventArgs e)
		{
			e.Handled = true;
			MessageBox.Show(e.Exception.ToString(), "Unhandled exception", MessageBoxButton.OK, MessageBoxImage.Error);
			Shutdown(MockPipeline.ExitCodeError);
		}
	}
}
