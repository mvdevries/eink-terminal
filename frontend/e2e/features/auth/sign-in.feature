Feature: Sign in
  The owner signs in with a username and password.

  Scenario: Signing in with the right credentials opens the overview
    Given the server has the account "owner" with password "generic-password"
    When I open the address "/sign-in"
    And I fill in "Username" with "owner"
    And I fill in "Password" with "generic-password"
    And I press "Sign in"
    Then I am on "/overview"
