Feature: System settings
    As the owner I want the server to have usable default settings on the first run.

Scenario: Seeding creates the default settings once
    Given the default settings are seeded twice
    Then there is exactly 1 settings row
    And the settings have the default retention of 1 hour
