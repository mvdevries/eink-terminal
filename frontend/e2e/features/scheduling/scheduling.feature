Feature: Scheduling
  The owner plans the week with day plans, blocks and slides.

  Background:
    Given the schedule has a day plan "Workday" with a block from 08:00 to 09:00

  Scenario: The schedule opens a block from the week grid
    When I open the address "/schedule"
    Then I see the heading "Schedule"
    When I open the block "08:00–09:00" in the grid
    Then I am on "/schedule/blocks/block-1"
    And I see the heading "08:00–09:00"

  Scenario: A new day plan appears in the day plans table
    When I open the address "/schedule/day-plans"
    And I choose the action "New day plan"
    And I fill in "Name" with "Holiday"
    And I choose the action "Create day plan"
    Then I see text containing "Holiday"

  Scenario: A block that overlaps another block is refused
    When I open the address "/schedule/blocks/new?dayPlanId=plan-1"
    And I fill in "Start" with "08:30"
    And I fill in "End" with "09:30"
    And I choose the action "Save block"
    Then I see text containing "This block overlaps another block in the day plan"

  Scenario: A slide is added to a block
    When I open the address "/schedule/blocks/block-1/slides/new?dayPlanId=plan-1"
    And I pick the view "Clock"
    And I choose the action "Add slide"
    Then I am on "/schedule/blocks/block-1"
