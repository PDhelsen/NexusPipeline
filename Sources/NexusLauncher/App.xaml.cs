using NexusLauncher.Adapter;
using NexusLauncher.Presentation;
using NexusPipeline.Pipeline;
using NexusPipeline.Uitls;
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

			Pipeline pipeline = new Pipeline();
			OperationExecutor executor = new OperationExecutor(pipeline);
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
			Shutdown(Constants.ExitCodeError);
		}
	}
}
