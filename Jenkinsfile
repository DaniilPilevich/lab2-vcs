pipeline {
    agent any

    environment {
        PROJECT_NAME = 'lab2-vcs'
        DOTNET_CONFIGURATION = 'Release'
    }

    stages {
        stage('Checkout') {
            steps {
                echo "Клонирование проекта ${env.PROJECT_NAME}..."
                checkout scm
            }
        }

        stage('Setup') {
            steps {
                echo 'Восстановление зависимостей...'
                bat 'dotnet restore Lab1.Notifications.sln'
            }
        }

        stage('Build') {
            steps {
                echo 'Сборка проекта...'
                bat 'dotnet build Lab1.Notifications.sln -c Release --no-restore'
            }
        }

        stage('Lint') {
            steps {
                echo 'Статический анализ: StyleCop, SonarAnalyzer, SecurityCodeScan...'
                bat 'dotnet build NotificationSystem\\NotificationSystem.csproj -c Release --no-restore > analysis-ci.txt'
            }
            post {
                always {
                    archiveArtifacts artifacts: 'analysis-ci.txt', allowEmptyArchive: true
                }
            }
        }

        stage('Test') {
            steps {
                echo 'Запуск тестов...'
                bat 'dotnet test Lab1.Notifications.sln -c Release --no-build --verbosity normal'
            }
        }

        stage('Archive') {
            steps {
                echo 'Сохранение артефакта...'
                bat '''
                    if not exist artifacts mkdir artifacts
                    echo Build %BUILD_NUMBER% > artifacts\\build.txt
                    dotnet publish NotificationSystem\\NotificationSystem.csproj -c Release -o artifacts\\publish
                '''
                archiveArtifacts artifacts: 'artifacts/**', allowEmptyArchive: true
            }
        }
    }

    post {
        always {
            echo "Pipeline завершён. Номер сборки: ${env.BUILD_NUMBER}"
        }
        success {
            echo 'Все этапы прошли успешно!'
        }
        failure {
            echo 'Один из этапов завершился с ошибкой'
        }
    }
}
