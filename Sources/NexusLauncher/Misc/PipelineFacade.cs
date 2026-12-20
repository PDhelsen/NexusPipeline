using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPipeline.Commands;
using NexusPipeline.Configuration;
using NexusPipeline.Execution;
using NexusPipeline.Services;
using System.Windows.Threading;

namespace NexusLauncher.Misc
{
	public abstract class PipelineFacade : ObservableObject, IDisposable
	{
		protected readonly IRunner _runner;
		protected readonly IConfigurations _configurations;
		private readonly Dispatcher _dispatcher;
		private bool _projectHasChanged;

		public bool Running => _runner.IsRunning;
		public bool NotRunning => !Running;
		protected bool IsRunning() => Running;
		protected bool IsNotRunning() => !Running;

		protected virtual IRelayCommand[] RelayCommands => Array.Empty<IRelayCommand>();

		public PipelineFacade(IRunner runner, IConfigurations configurations)
		{
			_dispatcher = App.Current.Dispatcher;

			_runner = runner;
			_configurations = configurations;

			_runner.OnRun += HandleOnRun;
			_runner.OnExecute += HandleOnExecute;
			_configurations.OnProjectChanged += HandleOnProjectChanged;
			_configurations.OnProjectsChanged += HandleProjectsChanged;
		}

		public virtual void Dispose()
		{
			_runner.OnRun -= HandleOnRun;
			_runner.OnExecute -= HandleOnExecute;
			_configurations.OnProjectChanged -= HandleOnProjectChanged;
			_configurations.OnProjectsChanged -= HandleProjectsChanged;
		}

		private void HandleOnRun(ExecutorState state, CommandDescriptor? descriptor)
		{
			_dispatcher.InvokeAsync(() =>
			{
				if (state == ExecutorState.BeforeExecuting)
				{
					_projectHasChanged = false;
				}
				else if (state == ExecutorState.AfterExecuting)
				{
					if (_projectHasChanged)
					{
						OnProjectChangedAndFinishRunning();
					}

					_projectHasChanged = false;
				}

				OnRun(state, descriptor);
				Repaint();
			});
		}
		private void HandleOnExecute(ExecutorState state, CommandDescriptor? descriptor)
		{
			_dispatcher.InvokeAsync(() =>
			{
				OnExecute(state, descriptor);
				Repaint();
			});
		}
		private void HandleOnProjectChanged(IConfigurationProject? project)
		{
			_dispatcher.InvokeAsync(() =>
			{
				_projectHasChanged = true;
				OnProjectChanged(project);
				Repaint();
			});
		}
		private void HandleProjectsChanged(IConfigurationProject? project, bool added)
		{
			_dispatcher.InvokeAsync(() =>
			{
				OnProjectsChanged(project, added);
				Repaint();
			});
		}

		protected virtual void OnRun(ExecutorState state, CommandDescriptor? descriptor) { }
		protected virtual void OnExecute(ExecutorState state, CommandDescriptor? descriptor) { }
		protected virtual void OnProjectChanged(IConfigurationProject? project) { }
		protected virtual void OnProjectsChanged(IConfigurationProject? project, bool added) { }
		protected virtual void OnProjectChangedAndFinishRunning() { }

		protected virtual void Repaint()
		{
			OnPropertyChanged();
			OnPropertyChanged(nameof(Running));
			OnPropertyChanged(nameof(NotRunning));

			foreach (var command in RelayCommands)
			{
				command.NotifyCanExecuteChanged();
			}
		}
	}
}
