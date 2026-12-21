@Google
@Search
@Default
@External
Feature: Google search

Scenario: 2. Validate google search engine
	Given user has opened 'google' search engine
	When user search by 'Playwright .NET' search word
	Then user sees that captcha is opened
