@Regression @E2E
Feature: EmptySearchResults

Scenario: Search for missing
    Given the local search page is open
    When I submit "missing"
    Then no results are shown
