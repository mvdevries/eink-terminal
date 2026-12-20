Feature: Pairing a device through the BYOS protocol
    As the owner I want a new device to sign up by itself so I can claim it,
    and it gets its screen afterwards.

Scenario: A new device signs up, is claimed and gets its screen
    Given a new device with an unknown MAC address
    When the device signs up through "/api/setup"
    Then the HTTP status code is 200
    And the device has received an api_key and a friendly_id
    When the device fetches its screen through "/api/display"
    Then the HTTP status code is 200
    And the device shows the waiting state
    When the owner claims the device as "Kitchen"
    And the device fetches its screen through "/api/display/current" with underscore headers
    Then the HTTP status code is 200
    And the device shows its own screen

Scenario: A claimed device has an empty planning
    Given a new device with an unknown MAC address
    When the device signs up through "/api/setup"
    And the owner claims the device as "Kitchen"
    Then the device has an empty planning
