using System.Windows;

namespace NexusLauncher;

public partial class App : Application
{
	protected override void OnStartup(StartupEventArgs e)
	{
		base.OnStartup(e);

		Console.WriteLine("Hello World!");
		Console.WriteLine(Environment.CurrentDirectory);
	}
}

