Feature: Snel schermen aflopen met de knop
    Als eigenaar wil ik met de knop snel een paar gekozen schermen aflopen.

Scenario: Een knopdruk toont het eerste scherm van de cyclus
    Given een geclaimd device met 2 schermen om uit te kiezen
    And de cyclus van het device staat aan met een timeout van 30 seconden
    When de eigenaar op de knop van het device drukt
    Then is de HTTP-statuscode 200
    And toont het device scherm 1 van de cyclus
    And vraagt het device na 30 seconden een nieuw scherm

Scenario: Een tweede knopdruk binnen de timeout toont het volgende scherm
    Given een geclaimd device met 2 schermen om uit te kiezen
    And de cyclus van het device staat aan met een timeout van 30 seconden
    When de eigenaar op de knop van het device drukt
    And er 10 seconden verstrijken
    And de eigenaar op de knop van het device drukt
    Then is de HTTP-statuscode 200
    And toont het device scherm 2 van de cyclus

Scenario: Een knopdruk na de timeout begint weer bij het eerste scherm
    Given een geclaimd device met 2 schermen om uit te kiezen
    And de cyclus van het device staat aan met een timeout van 30 seconden
    When de eigenaar op de knop van het device drukt
    And er 10 seconden verstrijken
    And de eigenaar op de knop van het device drukt
    And er 31 seconden verstrijken
    And de eigenaar op de knop van het device drukt
    Then is de HTTP-statuscode 200
    And toont het device scherm 1 van de cyclus

Scenario: Een geplande wake toont het normale rooster
    Given een geclaimd device met 2 schermen om uit te kiezen
    And de cyclus van het device staat aan met een timeout van 30 seconden
    When het device op de timer wakker wordt
    Then is de HTTP-statuscode 200
    And toont het device zijn eigen scherm

Scenario: De eigenaar stelt de cyclus van een device in
    Given een geclaimd device met 2 schermen om uit te kiezen
    And ik ben ingelogd als eigenaar "beheerder" met wachtwoord "correct-horse"
    When ik de cyclus van het device instel op alle schermen met timeout 45
    Then is de HTTP-statuscode 200
    When ik de cyclus van het device opvraag
    Then is de HTTP-statuscode 200
    And staat de cyclus aan met alle schermen en een timeout van 45 seconden
