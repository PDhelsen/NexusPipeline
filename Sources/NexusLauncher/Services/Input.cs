using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using NexusPipeline.Services;
using NexusPipeline.Services.Common;
using System.Windows;

namespace NexusLauncher.Services
{
	[Service(ServiceLifetime.Singleton, typeof(IInput))]
	internal class InputLauncher : Input
	{
		public override Task<string> GetInput()
		{
			throw new NotImplementedException();
		}

		public override Task<bool> GetConfirmation(string message = "")
		{
			MessageBoxResult result = MessageBox.Show(
				message,
				"Confirm",
				MessageBoxButton.YesNo,
				MessageBoxImage.Warning
			);

			return Task.FromResult(result == MessageBoxResult.Yes);
		}

		public override Task<string> OpenFileDialogue(string title, string path, bool directory = false)
		{
			if (directory)
			{
				var dialog = new OpenFolderDialog
				{
					Title = title,
					DefaultDirectory = path,
				};

				string result = string.Empty;
				if (dialog.ShowDialog() == true)
				{
					result = dialog.FolderName;
				}

				return Task.FromResult(result);
			}
			else
			{
				var dialog = new OpenFileDialog
				{
					Title = title,
					DefaultDirectory = path,
				};

				string result = string.Empty;
				if (dialog.ShowDialog() == true)
				{
					result = dialog.FileName;
				}

				return Task.FromResult(result);
			}
		}
	}
}
