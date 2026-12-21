namespace Gideon.Automation.Selenium.Model.Platform.Element;

public interface IHtmlElementsCollection<out THtmlElement> : IEnumerable<THtmlElement>
	where THtmlElement : IHtmlElement
{
}
