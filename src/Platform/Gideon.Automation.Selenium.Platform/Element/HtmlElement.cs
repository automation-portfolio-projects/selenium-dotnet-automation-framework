using Gideon.Automation.Selenium.Model.Platform.Element;
using Gideon.Automation.Selenium.Model.Platform.Locator;
using Gideon.Automation.Selenium.Platform.Factory;

namespace Gideon.Automation.Selenium.Platform.Element;

public class HtmlElement : IHtmlElement
{
	private const int RetryCount = 2;

	private IWebElement _nativeElement;

	public virtual bool Exists
	{
		get
		{
			try
			{
				// Poke element.
				// ReSharper disable once UnusedVariable
				var text = ReInitNativeElement().Text;
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
	}

	public virtual bool Enabled =>
		Do.Retry(() => GetDisplayed() && GetNativeElement().Enabled, RetryCount);

	public SearchStrategy SearchStrategy { get; set; }

	public INative Parent { get; set; }

	public void SendKeys(string value) => GetNativeElement().SendKeys(value);

	public TElement Find<TElement>(Locator locator)
		where TElement : IHtmlElement, new() => ElementFactory.Create<TElement>(this, locator);

	public IEnumerable<TElement> FindAll<TElement>(Locator locator)
		where TElement : IHtmlElement, new()
	{
		var elementsCollection = CollectionFactory.Create<TElement>(this, locator);
		foreach (var element in elementsCollection)
		{
			yield return element;
		}
	}

	IWebElement INative.FindElement(Locator locator, int index) =>
		GetNativeElement().FindElement(locator.ToSeleniumLocator());

	IReadOnlyCollection<IWebElement> INative.FindElements(Locator locator) =>
		GetNativeElement().FindElements(locator.ToSeleniumLocator());

	public string GetAttribute(string attribute) =>
		Do.Retry(() => GetNativeElement().GetAttribute(attribute));

	public virtual bool GetDisplayed() => Do.Retry(() => Exists && GetNativeElement().Displayed, RetryCount);

	void IHtmlElement.SetNativeElement(IWebElement nativeElement) => _nativeElement = nativeElement;

	public IWebElement GetNativeElement()
	{
		var timeout = Stopwatch.StartNew();
		Exception innerException = null;
		while (timeout.Elapsed <= TimeSpan.FromSeconds(30))
		{
			try
			{
				return ReInitNativeElement();
			}
			catch (NotFoundException ex)
			{
				innerException = ex;
			}
			catch (StaleElementReferenceException ex)
			{
				innerException = ex;
			}
			catch (InvalidElementStateException ex)
			{
				innerException = ex;
			}

			Thread.Sleep(10);
		}

		throw new ElementNotFoundException($"Can not find element {SearchStrategy.Locator.Using}", innerException);
	}

	public virtual void Click() => Wait.For(() =>
										{
											try
											{
												GetNativeElement().Click();
												return true;
											}
											catch (StaleElementReferenceException)
											{
												return false;
											}
											catch (InvalidOperationException e)
											{
												if (e.Message.Contains("is not clickable at point"))
												{
													return false;
												}

												throw;
											}
										});

	public virtual string GetText() => Do.Retry(
			() =>
		{
			var textValue = GetNativeElement().Text;
			return string.IsNullOrEmpty(textValue) ? GetAttribute("textContent")?.Trim() : textValue;
		}, RetryCount);

	public override string ToString() =>
		$"{GetType().Name}. {SearchStrategy.Locator}";

	public bool HasClass(string className) =>
		GetNativeElement().GetAttribute("class").Contains(className);

	public bool HasProperty(string property) =>
		GetNativeElement().GetDomProperty(property) != null;

	private IWebElement ReInitNativeElement()
	{
		if (_nativeElement == null || !_nativeElement.Exists())
		{
			_nativeElement = Parent.FindElement(SearchStrategy.Locator, SearchStrategy.Index);
		}

		return _nativeElement;
	}
}
