using System.Diagnostics;
using System.Text;

namespace Gideon.Automation.Extensions.Waiters;

public static class WaitFor
{
	public static void Condition(Func<bool> waitCondition, string timeoutMessage,
		ExceptionsDuringWait ignoreExceptionsDuringWait = ExceptionsDuringWait.Ignore) => Condition(waitCondition, timeoutMessage, TimeSpan.FromSeconds(30), ignoreExceptionsDuringWait);

	public static void Condition(Func<bool> waitCondition, string timeoutMessage, TimeSpan maxWaitTime) => Condition(waitCondition, timeoutMessage, maxWaitTime, ExceptionsDuringWait.Ignore);

	public static async Task Condition(Func<Task<bool>> waitCondition, Func<string> timeoutMessage, TimeSpan maxWaitTime, TimeSpan? step = null) => await Condition(waitCondition, timeoutMessage, maxWaitTime, ExceptionsDuringWait.Ignore, step);

	/// <summary>
	/// Wait for the passed function to return true. Throws exception when passed function has returned false on every call
	/// </summary>
	/// <param name="waitCondition">Function that is expected to return true before timeout. Upon retrieving true the waiter returns.</param>
	/// <param name="timeoutMessage">Verbose error message that explains why the function never returned true.</param>
	/// <param name="maxWaitTime">Maximum timeout. When it's reached, an error with the timeout message is thrown.</param>
	public static async Task Condition(Func<Task<bool>> waitCondition, string timeoutMessage, TimeSpan maxWaitTime) => await Condition(waitCondition, timeoutMessage, maxWaitTime, ExceptionsDuringWait.Ignore);

	private static async Task Condition(Func<Task<bool>> waitCondition, Func<string> timeoutMessage, TimeSpan maxWaitTime,
		ExceptionsDuringWait ignoreExceptionsDuringWait, TimeSpan? step = null)
	{
		var exceptionsDuringWait = new StringBuilder();
		var stopwatch = Stopwatch.StartNew();

		step ??= CalculateWaitStep(maxWaitTime);

		do
		{
			try
			{
				if (await waitCondition())
				{
					return;
				}
			}
			catch (Exception e)
			{
				if (ignoreExceptionsDuringWait == ExceptionsDuringWait.Collect)
				{
					exceptionsDuringWait.AppendLine(e.Message);
				}

				if (ignoreExceptionsDuringWait == ExceptionsDuringWait.CollectWithStackTrace)
				{
					exceptionsDuringWait.AppendLine(e.ToString());
				}
			}

			await Task.Delay(step.Value);
		}
		while (stopwatch.Elapsed < maxWaitTime);

		var exceptionMsg = $"Timeout after {maxWaitTime.TotalSeconds} seconds: {timeoutMessage()}";
		if ((ignoreExceptionsDuringWait == ExceptionsDuringWait.Collect
			 || ignoreExceptionsDuringWait == ExceptionsDuringWait.CollectWithStackTrace)
			&& !string.IsNullOrEmpty(exceptionsDuringWait.ToString()))
		{
			throw new Exception($"{exceptionMsg} . Exceptions During Wait:( {exceptionsDuringWait} )");
		}

		throw new Exception(exceptionMsg);
	}

	private static void Condition(Func<bool> waitCondition, string timeoutMessage, TimeSpan maxWaitTime,
		ExceptionsDuringWait ignoreExceptionsDuringWait)
	{
		var exceptionsDuringWait = new StringBuilder();
		var stopwatch = Stopwatch.StartNew();

		var step = CalculateWaitStep(maxWaitTime);

		// set checks count
		var checksDone = 0;

		// try till max time elapsed
		while (stopwatch.Elapsed < maxWaitTime || checksDone == 0)
		{
			try
			{
				if (waitCondition())
				{
					return;
				}
			}
			catch (Exception e)
			{
				if (ignoreExceptionsDuringWait == ExceptionsDuringWait.Collect)
				{
					// if an exception occurred , save exception Message
					exceptionsDuringWait.AppendLine(e.Message);
				}

				if (ignoreExceptionsDuringWait == ExceptionsDuringWait.CollectWithStackTrace)
				{
					// if an exception occurred , save exception Message
					exceptionsDuringWait.AppendLine(e.ToString());
				}
			}

			// increase number of checks performed
			checksDone++;

			// wait some time before second attempt
			Thread.Sleep(step);
		}

		var exceptionMsg = $"Timeout after {maxWaitTime.TotalSeconds} seconds: {timeoutMessage}";
		if ((ignoreExceptionsDuringWait == ExceptionsDuringWait.Collect ||
			 ignoreExceptionsDuringWait == ExceptionsDuringWait.CollectWithStackTrace) &&
			string.IsNullOrEmpty(exceptionsDuringWait.ToString()))
		{
			throw new Exception(exceptionMsg);
		}

		throw new Exception($"{exceptionMsg} . Exceptions During Wait:( {exceptionsDuringWait} )");
	}

	private static async Task Condition(Func<Task<bool>> waitCondition, string timeoutMessage, TimeSpan maxWaitTime,
		ExceptionsDuringWait ignoreExceptionsDuringWait)
	{
		StringBuilder exceptionsDuringWait = new StringBuilder();
		Stopwatch stopwatch = Stopwatch.StartNew();

		var step = CalculateWaitStep(maxWaitTime);

		int checksDone = 0;

		while (stopwatch.Elapsed < maxWaitTime || checksDone == 0)
		{
			try
			{
				if (await waitCondition())
				{
					return;
				}
			}
			catch (Exception e)
			{
				if (ignoreExceptionsDuringWait == ExceptionsDuringWait.Collect)
				{
					exceptionsDuringWait.AppendLine(e.Message);
				}

				if (ignoreExceptionsDuringWait == ExceptionsDuringWait.CollectWithStackTrace)
				{
					exceptionsDuringWait.AppendLine(e.ToString());
				}
			}

			checksDone++;
			await Task.Delay(step);
		}

		string exceptionMsg = $"Timeout after {maxWaitTime.TotalSeconds} seconds: {timeoutMessage}";
		if ((ignoreExceptionsDuringWait == ExceptionsDuringWait.Collect
			 || ignoreExceptionsDuringWait == ExceptionsDuringWait.CollectWithStackTrace)
			&& !string.IsNullOrEmpty(exceptionsDuringWait.ToString()))
		{
			throw new Exception($"{exceptionMsg} . Exceptions During Wait:( {exceptionsDuringWait} )");
		}

		throw new Exception(exceptionMsg);
	}

	private static TimeSpan CalculateWaitStep(TimeSpan maxWaitTime)
	{
		var step = TimeSpan.FromMilliseconds(maxWaitTime.TotalMilliseconds / 20);
		if (step.TotalMilliseconds > 200)
		{
			step = TimeSpan.FromMilliseconds(200);
		}
		else if (step.TotalMilliseconds < 10)
		{
			step = TimeSpan.FromMilliseconds(10);
		}

		return step;
	}
}
