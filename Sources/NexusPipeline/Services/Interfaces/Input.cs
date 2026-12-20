using NexusPipeline.Misc;

namespace NexusPipeline.Services
{
	public interface IInput
	{
		public Task<string> GetInput();
		public Task<bool> GetConfirmation(string message = "");
		public Task<string> OpenFileDialogue(string title, string path, bool directory = false);
	}
}
