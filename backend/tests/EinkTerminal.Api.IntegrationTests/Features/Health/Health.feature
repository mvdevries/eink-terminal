Feature: Health-check
    As an administrator I want to see whether the API is healthy, without signing in.

Scenario Outline: The health endpoint reports healthy
    When I call "GET" "<path>"
    Then the HTTP status code is 200
    And the API answers with "Healthy"

Examples:
    | path          |
    | /health/live  |
    | /health/ready |
