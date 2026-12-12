Feature: Overview and device detail
  The overview shows the paired device and links through to its detail screen.

  Scenario: Open the device detail from the overview
    Given a paired device named "Living room"
    When I open the address "/overview"
    Then I see the device card "Living room"
    When I open the device "Living room"
    Then I am on the detail screen of "Living room"
    And I see the log line "Display refreshed"

  Scenario: Rename a device from its detail screen
    Given a paired device named "Living room"
    When I open the address "/device/device-one"
    And I rename the device to "Kitchen"
    Then I see the heading "Kitchen"
