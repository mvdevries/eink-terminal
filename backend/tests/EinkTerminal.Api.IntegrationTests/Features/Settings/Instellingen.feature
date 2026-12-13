Feature: Systeeminstellingen beheren
    Als eigenaar wil ik de systeeminstellingen inzien en aanpassen,
    zodat ik de verversing, bewaartermijn en teksten kan afstemmen.

Scenario: De instellingen opvragen, bijwerken en teruglezen
    Given de standaardinstellingen zijn geseed
    And ik ben ingelogd als eigenaar "beheerder" met wachtwoord "correct-horse"
    When ik de instellingen opvraag
    Then is de HTTP-statuscode 200
    And toont het antwoord de standaardinstellingen
    When ik de instellingen bijwerk naar verversing 120 tot 1800, bewaartermijn 14, idle-tekst "Back soon" en tijdzone "UTC"
    Then is de HTTP-statuscode 200
    When ik de instellingen opvraag
    Then is de HTTP-statuscode 200
    And toont het antwoord verversing 120 tot 1800, bewaartermijn 14, idle-tekst "Back soon" en tijdzone "UTC"
