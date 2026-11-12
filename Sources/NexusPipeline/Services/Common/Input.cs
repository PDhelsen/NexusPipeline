namespace NexusPipeline.Services.Common
{
	public interface IInput
	{
		public CancellationToken CreateCancellable();
		public CancellationToken GetCancellable();
		public void ReleaseCancellable();
		public void Cancel();

		public Task<string> GetInput();
	}
}
