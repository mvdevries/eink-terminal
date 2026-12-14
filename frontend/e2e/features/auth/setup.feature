Feature: First-run setup
  The first visitor creates the one account of the server.

  Scenario: Creating the account signs the owner in
    Given the server has no account yet
    When I open the address "/setup"
    And I fill in "Name" with "Sample Owner"
    And I fill in "Username" with "owner"
    And I fill in "Password" with "generic-password"
    And I fill in "Repeat password" with "generic-password"
    And I press "Create account"
    Then I am on "/overview"
