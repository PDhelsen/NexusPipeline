namespace NexusPipeline.Utils
{
	public enum Status
	{
		NotStarted,
		Succeeded,
		SucceededWithError,
		Failed,
		Cancelled
	}

	public static class StatusExtension
	{
		public static bool TryUpdateStatus(this Status status, Status target, out Status result)
		{
			if (target < status)
			{
				result = status;
				return false;
			}

			result = target;
			return true;
		}

		public static int GetRelatedExitCode(this Status status)
		{
			switch (status)
			{
				case Status.Failed: return Constants.ExitCodeError;
				case Status.Cancelled: return Constants.ExitCodeCancel;
			}

			return Constants.ExitCodeSuccess;
		}

		public static Status GetRelatedStatus(this int exitCode)
		{
			switch (exitCode)
			{
				case Constants.ExitCodeSuccess: return Status.Succeeded;
				case Constants.ExitCodeError: return Status.Failed;
				case Constants.ExitCodeCancel: return Status.Cancelled;
			}

			return Status.Succeeded;
		}
	}
}
