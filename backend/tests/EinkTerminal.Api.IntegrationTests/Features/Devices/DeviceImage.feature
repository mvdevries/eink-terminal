Feature: A device fetches an image
    As a device I want to fetch the image my screen points to,
    so I can show it.

Scenario: An existing image is served as a PNG
    Given there is a rendered image with file name "slide-hash-0001"
    When the device fetches the image through "/api/images/slide-hash-0001"
    Then the HTTP status code is 200
    And the response is a PNG with the bytes of the image

Scenario: An unknown image gives not found
    When the device fetches the image through "/api/images/does-not-exist"
    Then the HTTP status code is 404

Scenario: A file name with a path is refused
    When the device fetches the image through "/api/images/..%2Fsecret"
    Then the HTTP status code is 404
