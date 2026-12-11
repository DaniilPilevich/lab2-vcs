// <copyright file="Program.cs" company="BarSU IST-41">
// Copyright (c) BarSU IST-41. Laboratory work, variant 7.
// </copyright>

namespace NotificationSystem
{
    using System.IO;
    using Newtonsoft.Json;
    using NotificationSystem.Abstractions;
    using NotificationSystem.Logging;
    using NotificationSystem.Models;
    using NotificationSystem.Notifiers;
    using NotificationSystem.Services;
    using NotificationSystem.Validation;
    using Serilog;

    /// <summary>
    /// Точка входа демонстрационного приложения.
    /// </summary>
    internal static class Program
    {
        private static int Main()
        {
            LoggerConfig.Initialize();
            AppLogger.Info("Приложение запущено");

            try
            {
                return Run();
            }
            catch (ArgumentException exception)
            {
                AppLogger.Error("Некорректные данные уведомления", exception);
                return 1;
            }
            catch (InvalidOperationException exception)
            {
                AppLogger.Error("Сбой доставки уведомления", exception);
                return 1;
            }
            catch (IOException exception)
            {
                AppLogger.Error("Не удалось записать notifications.json", exception);
                return 1;
            }
            catch (JsonException exception)
            {
                AppLogger.Error("Не удалось сериализовать результат", exception);
                return 1;
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static int Run()
        {
            User user = new()
            {
                Id = 1,
                Name = "Иван Иванов",
                Email = "ivan@mail.ru",
                Phone = "+777777777777",
            };

            var validation = new UserValidator().Validate(user);
            if (!validation.IsValid)
            {
                Log.Warning(
                    "Пользователь {UserId} не прошёл проверку. Ошибок: {Count}",
                    user.Id,
                    validation.Errors.Count);
                return 2;
            }

            Log.Debug("Пользователь {UserId} прошёл проверку", user.Id);
            const string message = "Ваш заказ №101 оформлен и передан в доставку.";

            List<INotifier> notifiers =
            [
                new SmsNotifier("api.sms-provider.com"),
                new EmailNotifier("smtp.gmail.com"),
                new PushNotifier("demo-push-key"),
            ];

            NotificationService service = new(notifiers);
            IReadOnlyList<NotificationRecord> baseRecords = service.Notify(user, message);

            Log.Information("Добавляем канал Telegram без изменения NotificationService");

            List<INotifier> extendedNotifiers =
            [
                .. notifiers,
                new TelegramNotifier("demo-bot-token"),
            ];
            NotificationService extendedService = new(extendedNotifiers);
            IReadOnlyList<NotificationRecord> extendedRecords = extendedService.Notify(user, message);

            var payload = new
            {
                Input = user,
                Message = message,
                Base = baseRecords,
                Extended = extendedRecords,
            };

            string json = JsonConvert.SerializeObject(payload, Formatting.Indented);
            File.WriteAllText("notifications.json", json, System.Text.Encoding.UTF8);
            Log.Information("Результаты сохранены в notifications.json");
            return 0;
        }
    }
}
