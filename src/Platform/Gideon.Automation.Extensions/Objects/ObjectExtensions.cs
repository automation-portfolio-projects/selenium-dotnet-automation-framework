namespace Gideon.Automation.Extensions.Objects;

public static class ObjectExtensions
{
	public static object GetPropertyValue(this object obj, string propertyName) =>
		obj.GetType().GetProperty(propertyName)?.GetValue(obj);

	public static void SetPropertyValue(this object obj, string propertyName, object value) =>
		obj.GetType().GetProperty(propertyName)?.SetValue(obj, value);
}
