using System.Collections.Specialized;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace NexusLauncher.Presentation
{
	public partial class RunnerPanel : UserControl
	{
		public RunnerPanel()
		{
			InitializeComponent();

			Loaded += (_, _) =>
			{
				if (DataContext is RunnerModel model)
				{
					model.Logs.CollectionChanged += OnLogsChanged;
				}
			};
			Unloaded += (_, _) =>
			{
				if (DataContext is RunnerModel model)
				{
					model.Logs.CollectionChanged -= OnLogsChanged;
				}
			};
		}

		private void OnLogsChanged(object? sender, NotifyCollectionChangedEventArgs e)
		{
			if (e.Action != NotifyCollectionChangedAction.Add)
			{
				return;
			}

			Dispatcher.BeginInvoke(() =>
			{
				Logs.ScrollIntoView(Logs.Items[^1]);
			}, System.Windows.Threading.DispatcherPriority.Background);
		}
	}
}
