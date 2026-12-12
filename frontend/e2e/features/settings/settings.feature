Feature: Settings
  The owner changes the server settings.

  Scenario: Rejecting an invalid refresh range and saving a valid one
    Given the server has stored settings
    When I open the address "/settings"
    Then I see the heading "Settings"
    When I set the maximum refresh to "30"
    And I save the settings
    Then I see the settings error "The maximum must be at least the minimum."
    When I set the maximum refresh to "1800"
    And I save the settings
    Then I see the settings confirmation "Settings saved"
