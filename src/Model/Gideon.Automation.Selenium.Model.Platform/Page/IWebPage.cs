using Gideon.Automation.Selenium.Model.Platform.Element;

namespace Gideon.Automation.Selenium.Model.Platform.Page;

public interface IWebPage : ISearchable, INative
{
	string Address { get; set; }
	string Title { get; set; }
	void Open();
	void Refresh();
}
