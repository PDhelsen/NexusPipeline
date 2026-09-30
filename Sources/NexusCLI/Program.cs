namespace NexusCLI;

internal class Program
{
	static void Main(string[] Args)
	{
		Console.WriteLine("Hello World!");
		Console.WriteLine(Environment.CurrentDirectory);

		Console.ReadKey(intercept: true);
	}
}
