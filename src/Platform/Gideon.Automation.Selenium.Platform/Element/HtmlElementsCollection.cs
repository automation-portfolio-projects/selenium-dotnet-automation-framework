using Gideon.Automation.Selenium.Model.Platform.Element;
using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Platform.Factory;


namespace Gideon.Automation.Selenium.Platform.Element;

public class HtmlElementsCollection<THtmlElement>(INative parent, Locator locator) : IHtmlElementsCollection<THtmlElement>
	where THtmlElement : IHtmlElement
{
	private INative Parent { get; } = parent;

	private Locator Locator { get; } = locator;

	IEnumerator IEnumerable.GetEnumerator() =>
		GetEnumerator();

	public IEnumerator<THtmlElement> GetEnumerator()
	{
		var nativeElements = Parent.FindElements(Locator);
		foreach (var nativeElement in nativeElements)
		{
			var htmlElement = ElementFactory.Create<THtmlElement>(Parent, Locator);
			htmlElement.SetNativeElement(nativeElement);
			yield return htmlElement;
		}
	}
}
