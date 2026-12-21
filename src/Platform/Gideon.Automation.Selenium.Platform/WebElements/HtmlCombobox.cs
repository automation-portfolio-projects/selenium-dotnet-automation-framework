using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Model.Platform.WebElement;
using Gideon.Automation.Selenium.Platform.Element;

namespace Gideon.Automation.Selenium.Platform.WebElements;

public class HtmlCombobox : HtmlElement, IHtmlCombobox
{
	private IEnumerable<HtmlElement> Options =>
		FindAll<HtmlElement>(new Locator(How.XPath, "./option")).ToArray();

	public string GetSelected() =>
		new SelectElement(GetNativeElement()).SelectedOption.Text;

	public string[] GetValues() =>
		Options.Select(i => i.GetText().Trim()).ToArray();

	public void Select(string value) =>
		new SelectElement(GetNativeElement())
			.SelectByText(value);
}
