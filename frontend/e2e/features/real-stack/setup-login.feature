@real-stack
Feature: Real stack first run
  A fresh server is set up, the owner signs in and sees the overview from the real backend.

  Scenario: Setting up a fresh server and signing in shows the overview
    When I open the address "/setup"
    And I fill in "Name" with "Sample Owner"
    And I fill in "Username" with "owner"
    And I fill in "Password" with "generic-password-123"
    And I fill in "Repeat password" with "generic-password-123"
    And I press "Create account"
    Then I am on "/overview"
    When I press "Sign out"
    Then I am on "/sign-in"
    When I fill in "Username" with "owner"
    And I fill in "Password" with "generic-password-123"
    And I press "Sign in"
    Then I am on "/overview"
    And I see the heading "Overview"
    And the navigation has the link "Schedule"
    And the overview has finished loading from the server
