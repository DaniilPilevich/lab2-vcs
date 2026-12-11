# История изменений

## [0.3.0] - 2026-12-11
### Добавлено
- Jenkinsfile: Checkout, Setup, Build, Lint, Test, Archive
- Статический анализ: StyleCop.Analyzers, SonarAnalyzer.CSharp, SecurityCodeScan
- Настройка Serilog (консоль Information, файл Debug, ротация 10 МБ / 7 дней)
- Общая проверка каналов без записи токенов и персональных данных в журнал

## [0.1.0] - 2026-11-13
### Добавлено
- Инициализация проекта ЛР №1 (система уведомлений, вариант 7)
- Слабая связность через INotifier и Dependency Injection
- Обёртка логирования AppLogger
- NuGet: Serilog, Newtonsoft.Json, FluentValidation
- Модульные тесты xUnit
- CI workflow (GitHub Actions)
