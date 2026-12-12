Feature: Device haalt een beeld op
    Als device wil ik het beeld ophalen waar mijn scherm naar verwijst,
    zodat ik het kan tonen.

Scenario: Een bestaand beeld wordt als PNG geleverd
    Given er is een gerenderd beeld met bestandsnaam "slide-hash-0001"
    When het device het beeld ophaalt via "/api/images/slide-hash-0001"
    Then is de HTTP-statuscode 200
    And is het antwoord een PNG met de bytes van het beeld

Scenario: Een onbekend beeld geeft niet gevonden
    When het device het beeld ophaalt via "/api/images/bestaat-niet"
    Then is de HTTP-statuscode 404

Scenario: Een bestandsnaam met een pad wordt geweigerd
    When het device het beeld ophaalt via "/api/images/..%2Fsecret"
    Then is de HTTP-statuscode 404
