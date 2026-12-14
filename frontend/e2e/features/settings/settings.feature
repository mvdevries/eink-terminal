Feature: Settings
  The owner changes the server settings.

  Scenario: Saving a changed refresh range
    Given the server has stored settings
    When I open the address "/settings"
    Then I see the heading "Settings"
    And the save button is disabled
    When I set the maximum refresh to "1800"
    Then the save button is enabled
    When I save the settings
    Then I see the settings confirmation "Settings saved"

  Scenario: Choosing an app view for the sleep screen is saved
    Given the server has stored settings
    And the server has an app named "Clock" with the view "Large clock"
    When I open the address "/settings"
    And I choose the app "Clock" with the view "Large clock" for "Sleep screen"
    And I save the settings
    Then I see the settings confirmation "Settings saved"
    And the screen "Sleep screen" shows the app "Clock" with the view "Large clock"
    And the screen "Nothing scheduled screen" shows the default screen
