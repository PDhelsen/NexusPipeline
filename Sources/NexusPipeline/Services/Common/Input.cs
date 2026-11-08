namespace NexusPipeline.Services.Common
{
	public interface IInput
	{
		public CancellationToken CreateCancellable();

		public Task<string> GetInput();
	}
}
