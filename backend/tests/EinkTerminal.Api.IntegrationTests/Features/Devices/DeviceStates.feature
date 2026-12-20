@real-display
Feature: Device screens without content
    As the owner I want my device to show a clear screen when nothing is playing,
    so I can see whether it is sleeping or has nothing scheduled.

Scenario: A device without a schedule shows the nothing scheduled screen
    Given a claimed device without a schedule
    When the device fetches its screen through "/api/display"
    Then the HTTP status code is 200
    And the device shows the nothing scheduled screen

Scenario: A device whose next block starts later today shows the sleeping screen
    Given the server uses time zone "Europe/Amsterdam"
    And an app with one view
    And a claimed device with a block from "16:00" to "17:00" later today
    And I am signed in as owner "admin" with password "correct-horse"
    When the device fetches its screen through "/api/display"
    Then the HTTP status code is 200
    And the device shows the sleeping screen
    When the owner asks what the device shows
    Then the HTTP status code is 200
    And the device is reported as sleeping until "2026-12-14T15:00:00Z"

Scenario: A chosen app view replaces the sleeping screen
    Given the server uses time zone "Europe/Amsterdam"
    And an app with one view
    And a claimed device with a block from "16:00" to "17:00" later today
    And I am signed in as owner "admin" with password "correct-horse"
    When the owner chooses the app view as the sleep screen
    Then the HTTP status code is 200
    When the planner runs
    And the device fetches its screen through "/api/display"
    Then the HTTP status code is 200
    And the device shows the render of the app view

Scenario: A failing render of the chosen app view falls back to the sleeping screen
    Given the server uses time zone "Europe/Amsterdam"
    And an app with one view
    And a claimed device with a block from "16:00" to "17:00" later today
    And I am signed in as owner "admin" with password "correct-horse"
    And the render worker is unavailable
    When the owner chooses the app view as the sleep screen
    And the planner runs
    And the render worker is available again
    And the device fetches its screen through "/api/display"
    Then the HTTP status code is 200
    And the device shows the sleeping screen
