using Gideon.Automation.Selenium.Model.Platform.Element;
using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.Factory;

internal static class CollectionFactory
{
	internal static IHtmlElementsCollection<THtmlElement> Create<THtmlElement>(
		INative parent,
		Locator locator)
		where THtmlElement : IHtmlElement, new() =>
			new HtmlElementsCollection<THtmlElement>(parent, locator);

	internal static object Create(Type type, INative parent, Locator locator)
	{
		var concreteType = typeof(HtmlElementsCollection<>)
			.MakeGenericType(type.GetGenericArguments());
		return Activator.CreateInstance(concreteType, parent, locator);
	}
}
