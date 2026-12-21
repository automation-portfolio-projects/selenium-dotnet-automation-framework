namespace Gideon.Automation.Extensions.Timeouts;

public class Timeouts
{
	public static TimeSpan Default => TimeSpan.FromSeconds(30);

	public static TimeSpan Element => TimeSpan.FromSeconds(10);

	public static TimeSpan Page => TimeSpan.FromSeconds(60);

	public static TimeSpan Loader => TimeSpan.FromSeconds(120);
}
