namespace Gideon.Automation.Extensions.Enumerable;

public static class EnumerableExtensions
{
	public static string ToDelimitedString<T>(this IEnumerable<T> source, Func<T, string> func) =>
		source.ToDelimitedString("?", func);

	public static string ToDelimitedString<T>(this IEnumerable<T> source, string delimiter, Func<T, string> func) =>
		string.Join(delimiter, source.Select(func).ToArray());

	public static T PickRandom<T>(this IEnumerable<T> source) => source.PickRandom(1).Single();

	public static IEnumerable<T> PickRandom<T>(this IEnumerable<T> source, int count) => source.Shuffle().Take(count);

	public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> source) => source.OrderBy(x => Guid.NewGuid());
}
