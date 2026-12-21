@Smoke @E2E
Feature: MatchingSearch

Scenario: Search for Selenium
    Given the local search page is open
    When I submit "Selenium"
    Then the result is "Selenium WebDriver"
