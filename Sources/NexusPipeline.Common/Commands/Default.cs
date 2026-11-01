using NexusPipeline.Commands;
using NexusPipeline.Utils;

namespace NexusPipeline.Common.Commands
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
