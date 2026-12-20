Feature: Eerste installatie en inloggen
    Als eigenaar wil ik bij de eerste start een account aanmaken en daarna inloggen,
    zodat alleen ik bij het beheer kan.

Scenario: Eerste installatie maakt de eigenaar aan en logt direct in
    Given er bestaat nog geen eigenaar
    When ik de installatie voltooi met gebruikersnaam "beheerder" en wachtwoord "correct-horse"
    Then is de HTTP-statuscode 204
    And ben ik ingelogd als "beheerder"

Scenario: Inloggen met de juiste gegevens geeft een sessie
    Given de eigenaar "beheerder" bestaat met wachtwoord "correct-horse"
    When ik inlog met gebruikersnaam "beheerder" en wachtwoord "correct-horse"
    Then is de HTTP-statuscode 204
    And ben ik ingelogd als "beheerder"

Scenario: Inloggen met een fout wachtwoord wordt geweigerd
    Given de eigenaar "beheerder" bestaat met wachtwoord "correct-horse"
    When ik inlog met gebruikersnaam "beheerder" en wachtwoord "fout-wachtwoord"
    Then is de HTTP-statuscode 401
