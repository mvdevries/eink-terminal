Feature: Health-check
    Als beheerder wil ik kunnen zien of de API gezond is, zonder in te loggen.

Scenario Outline: De health-endpoint meldt gezond
    When ik "GET" "<pad>" aanroep
    Then is de HTTP-statuscode 200
    And antwoordt de API met "Healthy"

Examples:
    | pad           |
    | /health/live  |
    | /health/ready |
