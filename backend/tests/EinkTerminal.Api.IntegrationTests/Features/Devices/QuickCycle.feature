Feature: Paging through screens with the button
    As the owner I want to page through a few chosen screens with the button.

Scenario: A button press shows the first screen of the cycle
    Given a claimed device with 2 screens to choose from
    And the cycle of the device is on with a timeout of 30 seconds
    When the owner presses the button of the device
    Then the HTTP status code is 200
    And the device shows screen 1 of the cycle
    And the device asks for a new screen after 30 seconds

Scenario: A second button press within the timeout shows the next screen
    Given a claimed device with 2 screens to choose from
    And the cycle of the device is on with a timeout of 30 seconds
    When the owner presses the button of the device
    And 10 seconds pass
    And the owner presses the button of the device
    Then the HTTP status code is 200
    And the device shows screen 2 of the cycle

Scenario: A button press after the timeout starts again at the first screen
    Given a claimed device with 2 screens to choose from
    And the cycle of the device is on with a timeout of 30 seconds
    When the owner presses the button of the device
    And 10 seconds pass
    And the owner presses the button of the device
    And 31 seconds pass
    And the owner presses the button of the device
    Then the HTTP status code is 200
    And the device shows screen 1 of the cycle

Scenario: A planned wake shows the normal planning
    Given a claimed device with 2 screens to choose from
    And the cycle of the device is on with a timeout of 30 seconds
    When the device wakes up on its timer
    Then the HTTP status code is 200
    And the device shows its own screen

Scenario: The owner sets up the cycle of a device
    Given a claimed device with 2 screens to choose from
    And I am signed in as owner "admin" with password "correct-horse"
    When I set the cycle of the device to all screens with timeout 45
    Then the HTTP status code is 200
    When I request the cycle of the device
    Then the HTTP status code is 200
    And the cycle is on with all screens and a timeout of 45 seconds
