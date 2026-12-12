Feature: Pair a device
  A device that calls home appears as pending and can be claimed with a name.

  Scenario: Claim a pending device
    Given a pending device with the address "00:00:00:00:00:AA"
    When I open the address "/device/pair"
    Then I see the pending device "00:00:00:00:00:AA"
    When I claim the pending device as "Hallway"
    Then I see the claim confirmation for "Hallway"
