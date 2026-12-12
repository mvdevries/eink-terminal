Feature: Apps
  The owner sees the installed apps and can upload a new one.

  Scenario: The apps screen offers uploading an app
    When I open the address "/apps"
    Then I see the heading "Apps"
    And I see the button "Upload app"
