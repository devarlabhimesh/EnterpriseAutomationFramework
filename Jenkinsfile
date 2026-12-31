pipeline {
    agent any

    environment {
        CONDUIT_Headless = 'true'
    }

    stages {
        stage('Build') {
            steps {
                bat 'if exist TestResults rmdir /s /q TestResults'
                bat 'if exist EnterpriseAutomation.Tests\\bin rmdir /s /q EnterpriseAutomation.Tests\\bin'
                bat 'dotnet build -c Release'
            }
        }

        stage('Test') {
            steps {
                withCredentials([usernamePassword(credentialsId: 'conduit-user',
                        usernameVariable: 'CONDUIT_UserEmail',
                        passwordVariable: 'CONDUIT_UserPassword')]) {
                    bat 'dotnet test -c Release --no-build --logger trx --results-directory TestResults'
                }
            }
        }
    }

    post {
        always {
            mstest testResultsFile: 'TestResults/*.trx'
            archiveArtifacts artifacts: 'TestResults/**, **/failure-*.png', allowEmptyArchive: true
        }
    }
}