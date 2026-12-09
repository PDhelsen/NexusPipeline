using NexusLauncher.Misc;
using System.Collections.Specialized;
using System.Windows.Controls;
using System.Windows.Threading;

namespace NexusLauncher.Presentation
{
	public partial class RunnerPanel : UserControl
	{
		private ScrollViewer? _scrollViewer;

		public RunnerPanel()
		{
			InitializeComponent();

			Logs.Loaded += (_, _) =>
			{
				_scrollViewer = Utils.FindVisualChild<ScrollViewer>(Logs);
			};

			Loaded += (_, _) =>
			{
				if (DataContext is RunnerModel model)
					model.Logs.CollectionChanged += OnLogsChanged;
			};

			Unloaded += (_, _) =>
			{
				if (DataContext is RunnerModel model)
					model.Logs.CollectionChanged -= OnLogsChanged;
			};
		}

		private void OnLogsChanged(object? sender, NotifyCollectionChangedEventArgs e)
		{
			if (e.Action != NotifyCollectionChangedAction.Add)
				return;

			Dispatcher.BeginInvoke(() =>
			{
				_scrollViewer?.ScrollToEnd();
			}, DispatcherPriority.Loaded);
		}
	}
}
