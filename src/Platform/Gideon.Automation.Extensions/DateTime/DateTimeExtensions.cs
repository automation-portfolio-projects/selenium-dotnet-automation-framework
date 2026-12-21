namespace Gideon.Automation.Extensions.DateTime;

public static class DateTimeExtensions
{
	public static string ToJsonDateTime(this System.DateTime date) =>
		date.ToString("yyyy-MM-ddTHH:mm:ss.fff\\Z");

	public static string ToJsonDateTime(this System.DateTime? date) =>
		date?.ToString("yyyy-MM-ddTHH:mm:ss.fff\\Z");
}

