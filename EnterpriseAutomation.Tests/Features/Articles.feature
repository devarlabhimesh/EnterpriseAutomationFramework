Feature: Articles

  @Regression
  Scenario: Signed-in user publishes an article
    Given I am signed in
    When I publish an article
      | title       | description | body      | tag        |
      | BDD article | Short text  | Body text | automation |
    Then the article page shows my title