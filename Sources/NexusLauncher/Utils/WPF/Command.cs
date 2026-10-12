using System.Windows.Input;

namespace NexusLauncher.Utils.WPF
{
	public class Command : ICommand
	{
		public event EventHandler? CanExecuteChanged;

		private readonly Action<object?> _callback;
		private readonly Predicate<object?>? _validation;

		public Command(Action<object?> Callback, Predicate<object?>? Validate = null)
		{
			_callback = Callback;
			_validation = Validate;
		}

		public void Execute(object? parameter) => _callback?.Invoke(parameter);

		public bool CanExecute(object? parameter) => _validation?.Invoke(parameter) ?? true;

		public void NotifyCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
	}
}
