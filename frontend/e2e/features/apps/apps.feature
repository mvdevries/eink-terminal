Feature: Apps
  The owner sees the installed apps, can upload a new one and opens one app.

  Scenario: The owner opens an installed app from the apps screen
    Given the server has an app named "Clock" with the view "Large clock"
    When I open the address "/apps"
    Then I see the heading "Apps"
    And I see the button "Upload app"
    When I open the app "Clock"
    Then I am on "/apps/app-sample"
    And I see the heading "Clock"
