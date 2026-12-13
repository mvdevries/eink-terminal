Feature: Device koppelen via het BYOS-protocol
    Als eigenaar wil ik dat een nieuw device zich vanzelf meldt en ik het kan claimen,
    zodat het daarna zijn scherm krijgt.

Scenario: Een nieuw device meldt zich, wordt geclaimd en krijgt zijn scherm
    Given een nieuw device met een onbekend MAC-adres
    When het device zich meldt via "/api/setup"
    Then is de HTTP-statuscode 200
    And heeft het device een api_key en een friendly_id gekregen
    When het device het scherm ophaalt via "/api/display"
    Then is de HTTP-statuscode 200
    And toont het device de wacht-toestand
    When de eigenaar het device claimt als "Keuken"
    And het device het scherm ophaalt via "/api/display/current" met underscore-headers
    Then is de HTTP-statuscode 200
    And toont het device zijn eigen scherm

Scenario: Een geclaimd device heeft een leeg rooster
    Given een nieuw device met een onbekend MAC-adres
    When het device zich meldt via "/api/setup"
    And de eigenaar het device claimt als "Keuken"
    Then heeft het device een leeg rooster
