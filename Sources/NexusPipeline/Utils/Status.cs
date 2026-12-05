using NexusPipeline.Services.Common;

namespace NexusPipeline.Utils
{
	public static class ExitCode
	{
		public const int Success = 0;
		public const int Error = -1;
		public const int Cancel = 130;
	}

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
				case Status.Cancelled: return ExitCode.Cancel;
				case Status.Failed: return ExitCode.Error;
			}

			return ExitCode.Success;
		}

		public static Status GetRelatedStatus(this int exitCode)
		{
			switch (exitCode)
			{
				case ExitCode.Cancel: return Status.Cancelled;
				case ExitCode.Error: return Status.Failed;
			}

			return exitCode == ExitCode.Success ? Status.Succeeded : Status.SucceededWithError;
		}

		public static bool ShouldTerminate(this Status status)
		{
			return status > Status.SucceededWithError;
		}

		public static LogLevel ToLogLevel(this Status status, int exitCode = ExitCode.Success) => status switch
		{
			Status.NotStarted => LogLevel.Warning,
			Status.Succeeded => LogLevel.Important,
			Status.SucceededWithError => LogLevel.Warning,
			Status.Quitted => exitCode == ExitCode.Success ? LogLevel.Important : LogLevel.Error,
			Status.Cancelled => exitCode == ExitCode.Success ? LogLevel.Important : LogLevel.Error,
			Status.Failed => LogLevel.Error,
			_ => LogLevel.Info
		};
	}
}
