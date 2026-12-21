using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;

namespace Gideon.Automation.Extensions.Enums;

public static class EnumExtensions
{
	public static T ToEnum<T>(this string value, bool ignoreCase = true) => (T)Enum.Parse(typeof(T), value, ignoreCase);

	public static string GetEnumMemberValue<T>(T value)
		where T : struct, IConvertible => typeof(T)
			.GetTypeInfo()
			.DeclaredMembers
			.SingleOrDefault(x => x.Name == value.ToString(CultureInfo.InvariantCulture))
			?.GetCustomAttribute<EnumMemberAttribute>(false)
			?.Value;

	public static string[] GetEnumMemberValues<T>(params T[] members)
		where T : struct, IConvertible => members.Select(GetEnumMemberValue).ToArray();

	public static T ToEnum<T>(string str)
	{
		var enumType = typeof(T);
		foreach (var name in Enum.GetNames(enumType))
		{
			var enumMemberAttribute = ((EnumMemberAttribute[])enumType.GetField(name).GetCustomAttributes(typeof(EnumMemberAttribute), true)).Single();
			if (enumMemberAttribute.Value == str)
			{
				return (T)Enum.Parse(enumType, name);
			}
		}

		return default;
	}
}
