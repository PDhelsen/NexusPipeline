using NexusPipeline.Utils;

namespace NexusPipeline.Commands.Common
{
	public class EmptyArgs : CommandArgs
	{
		public EmptyArgs()
		{
		}
	}

	public class DefaultResult : CommandResult
	{
		public DefaultResult(Status status) : base(status)
		{
		}
	}
}
