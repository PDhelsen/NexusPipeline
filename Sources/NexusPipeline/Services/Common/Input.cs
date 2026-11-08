namespace NexusPipeline.Services.Common
{
	public interface IInput
	{
		public CancellationToken CreateCancellable();

		public string GetInput();
	}
}
