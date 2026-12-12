Feature: Render history
  The owner browses the renders and inspects one of them.

  Scenario: Browsing the history and opening a render
    Given the server has two renders
    When I open the address "/history"
    Then I see the heading "Render history"
    And the history lists 2 renders
    When I open the first render in the history
    Then I see the heading "Render detail"
    And the render detail shows the file "file-2.png"
    And the render detail offers a previous render
