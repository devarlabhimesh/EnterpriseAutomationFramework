Feature: Login

  Background:
    Given I am on the login page

  @smoke
  Scenario Outline: Invalid credentials show an error
    When I log in with email "<email>" and password "<password>"
    Then I should see a login error message

    Examples:
      | email                        | password       |
      | nobody-555@example.com       | wrong-password |
      | nobody+tag-91827@example.com | P@ss w0rd!#    |