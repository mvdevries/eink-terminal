Feature: Change password and API tokens
  The owner changes the password and manages API tokens from the settings.

  Scenario: Changing the password confirms the change
    Given I am signed in as "owner" with password "generic-password"
    When I open the address "/settings"
    And I fill in "Current password" with "generic-password"
    And I fill in "New password" with "another-generic-password"
    And I fill in "Repeat new password" with "another-generic-password"
    And I press "Save password"
    Then I see the text "Password changed"

  Scenario: A created token shows its secret only once
    Given I am signed in as "owner" with password "generic-password"
    When I open the address "/settings"
    And I fill in "Name" with "Client"
    And I press "Create token"
    Then I see the text "generic-secret"
    And the token list shows "Client"
    When I press "I have stored it"
    Then I do not see the text "generic-secret"
    And the token list shows "Client"
