namespace NexusPipeline.Utils
{
	public enum Status
	{
		NotStarted,
		Succeeded,
		SucceededWithError,
		Quitted,
		Cancelled,
		Failed,
	}

	public static class StatusExtension
	{
		public static bool TryUpdateStatus(this Status current, Status target, out Status result)
		{
			result = current;

			if (current == target)
			{
				return false;
			}

			bool updated = current switch
			{
				Status.NotStarted =>
					target is Status.Succeeded
						or Status.SucceededWithError
						or Status.Failed
						or Status.Quitted
						or Status.Cancelled,

				Status.Succeeded =>
					target is Status.SucceededWithError
						or Status.Failed
						or Status.Quitted
						or Status.Cancelled,

				Status.SucceededWithError =>
					target is Status.Failed
						or Status.Quitted
						or Status.Cancelled,

				Status.Quitted or Status.Cancelled =>
					target == Status.Failed,

				Status.Failed => false,

				_ => false
			};

			if (updated)
			{
				result = target;
			}

			return updated;
		}

		public static int GetRelatedExitCode(this Status status)
		{
			switch (status)
			{
				case Status.Cancelled: return Constants.ExitCodeCancel;
				case Status.Failed: return Constants.ExitCodeError;
			}

			return Constants.ExitCodeSuccess;
		}

		public static Status GetRelatedStatus(this int exitCode)
		{
			switch (exitCode)
			{
				case Constants.ExitCodeCancel: return Status.Cancelled;
				case Constants.ExitCodeError: return Status.Failed;
			}

			return Status.Succeeded;
		}
	}
}
