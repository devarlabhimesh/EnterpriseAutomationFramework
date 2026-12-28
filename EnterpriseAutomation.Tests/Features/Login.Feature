Feature: Login

@smoke
Scenario: Unknown user sees an error
Given I am on the login page
When I log in with email "nobody-555@example.com" and password "wrong-password"
Then I should see a login error message