namespace NexusPipeline.Services.Common
{
	public interface IInput
	{
		public string GetParseableInput();

		public CancellationToken GetCancellable();
	}
}
