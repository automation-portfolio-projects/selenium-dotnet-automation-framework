using Autofac;

using Gideon.Automation.Selenium.Domain.Search;
using Gideon.Automation.Selenium.Model.Domain.Search;

namespace Gideon.Automation.Selenium.Domain.Autofac;

public class DomainModule : Module
{
	protected override void Load(ContainerBuilder builder)
	{
		base.Load(builder);

		// Steps

		// Context
		builder.RegisterType<SearchContext>().As<ISearchContext>();
		builder.RegisterType<SearchSteps>().As<ISearchSteps>();
		builder.RegisterType<SearchResultsSteps>().As<ISearchResultsSteps>();
	}
}
