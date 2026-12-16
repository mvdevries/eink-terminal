@narrow
Feature: Application shell
  The shell opens on the overview and offers the main navigation.

  Scenario: The root address opens the overview
    When I open the address "/"
    Then I am on "/overview"
    And I see the heading "Overview"

  Scenario: The navigation lists the main screens
    When I open the address "/overview"
    Then the navigation has the link "Apps"
    And the navigation has the link "Render history"

  Scenario: The app can be added to the home screen
    When I open the address "/overview"
    Then the app offers a web app manifest named "EInk terminal"
    And the app offers a home screen icon
