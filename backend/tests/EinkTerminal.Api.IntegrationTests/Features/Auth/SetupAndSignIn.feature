Feature: First-run setup and signing in
    As the owner I want to create an account on the first start and sign in afterwards,
    so only I can reach the management.

Scenario: The first-run setup creates the owner and signs in right away
    Given no owner exists yet
    When I complete the setup with username "admin" and password "correct-horse"
    Then the HTTP status code is 204
    And I am signed in as "admin"

Scenario: Signing in with the right credentials gives a session
    Given the owner "admin" exists with password "correct-horse"
    When I sign in with username "admin" and password "correct-horse"
    Then the HTTP status code is 204
    And I am signed in as "admin"

Scenario: Signing in with a wrong password is refused
    Given the owner "admin" exists with password "correct-horse"
    When I sign in with username "admin" and password "wrong-password"
    Then the HTTP status code is 401
