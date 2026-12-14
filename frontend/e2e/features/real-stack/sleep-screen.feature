@real-stack
Feature: Real stack sleep screen
  The owner picks an app view as the sleep screen and it is still chosen after a reload.

  Scenario: The chosen sleep screen app view stays chosen after reloading
    When I open the address "/sign-in"
    And I fill in "Username" with "owner"
    And I fill in "Password" with "generic-password-123"
    And I press "Sign in"
    Then I am on "/overview"
    When I open the address "/apps"
    And I upload a sample app named "Sample screen app" with the view "Sample screen view"
    And I open the address "/settings"
    And I choose the app "Sample screen app" with the view "Sample screen view" for "Sleep screen"
    And I save the settings
    Then I see the settings confirmation "Settings saved"
    When I reload the page
    Then the screen "Sleep screen" shows the app "Sample screen app" with the view "Sample screen view"
    And the screen "Nothing scheduled screen" shows the default screen
