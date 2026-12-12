Feature: System-instellingen
    Als eigenaar wil ik dat de server bij first-run bruikbare standaardinstellingen heeft.

Scenario: Seeding maakt eenmalig de standaardinstellingen aan
    Given de standaardinstellingen worden tweemaal geseed
    Then is er precies 1 instellingen-rij
    And heeft de instelling de standaard idle-tekst "No slide scheduled"
