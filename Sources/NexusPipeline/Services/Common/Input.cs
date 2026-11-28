using NexusPipeline.Utils;

namespace NexusPipeline.Services.Common
{
	public interface IInput
	{
		public CancellationToken CreateCancellable();
		public CancellationToken GetCancellable();
		public CancellationToken TryGetCancellable();
		public void ReleaseCancellable();
		public void Cancel();

		public Task<string> GetInput();
		public Task<bool> GetConfirmation(string message = "");
		public Task<string> OpenFileDialogue(string title, string path, bool directory = false);
	}

	public abstract class Input : IInput
	{
		protected CancellationTokenSource? _cancel;

		public CancellationToken CreateCancellable()
		{
			if (_cancel != null)
			{
				throw new FlowException("A cancellable is already active");
			}

			_cancel = new CancellationTokenSource();
			return _cancel.Token;
		}

		public CancellationToken GetCancellable()
		{
			if (_cancel == null)
			{
				throw new FlowException("No cancellable available");
			}

			return _cancel.Token;
		}

		public CancellationToken TryGetCancellable()
		{
			return _cancel != null ? _cancel.Token : CancellationToken.None;
		}

		public void ReleaseCancellable()
		{
			if (_cancel == null)
			{
				throw new FlowException("No cancellable available");
			}

			_cancel.Dispose();
			_cancel = null;
		}

		public void Cancel()
		{
			if (_cancel == null)
			{
				throw new FlowException("No cancellable available");
			}

			_cancel.Cancel();
		}

		public abstract Task<string> GetInput();
		public abstract Task<bool> GetConfirmation(string message = "");
		public abstract Task<string> OpenFileDialogue(string title, string path, bool directory = false);
	}
}
