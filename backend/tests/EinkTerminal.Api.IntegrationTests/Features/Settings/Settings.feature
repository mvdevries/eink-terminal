Feature: Managing the system settings
    As the owner I want to view and change the system settings,
    so I can tune the refresh, the retention and the screens.

Scenario: Requesting, updating and reading back the settings
    Given the default settings are seeded
    And I am signed in as owner "admin" with password "correct-horse"
    When I request the settings
    Then the HTTP status code is 200
    And the response shows the default settings
    When I update the settings to refresh 120 to 1800 and retention 14 hours
    Then the HTTP status code is 200
    When I request the settings
    Then the HTTP status code is 200
    And the response shows refresh 120 to 1800, retention 14 hours and the time zone of the server
