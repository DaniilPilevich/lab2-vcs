// <copyright file="NotificationService.cs" company="BarSU IST-41">
// Copyright (c) BarSU IST-41. Laboratory work, variant 7.
// </copyright>

namespace NotificationSystem.Services
{
    using NotificationSystem.Abstractions;
    using NotificationSystem.Models;
    using Serilog;

    /// <summary>
    /// Рассылает одно уведомление по всем внедрённым каналам.
    /// </summary>
    public sealed class NotificationService
    {
        private readonly IReadOnlyList<INotifier> notifiers;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationService"/> class.
        /// </summary>
        /// <param name="notifiers">Каналы доставки.</param>
        public NotificationService(IEnumerable<INotifier> notifiers)
        {
            ArgumentNullException.ThrowIfNull(notifiers);
            this.notifiers = notifiers.ToList();
        }

        /// <summary>
        /// Отправляет сообщение через каждый канал и возвращает записи об отправке.
        /// </summary>
        /// <param name="user">Получатель.</param>
        /// <param name="message">Текст уведомления.</param>
        /// <returns>Записи в порядке каналов.</returns>
        public IReadOnlyList<NotificationRecord> Notify(User user, string message)
        {
            ArgumentNullException.ThrowIfNull(user);
            if (string.IsNullOrWhiteSpace(message))
            {
                throw new ArgumentException("Текст уведомления не задан.", nameof(message));
            }

            Log.Information(
                "Оповещение пользователя {UserId}. Каналов: {Count}",
                user.Id,
                this.notifiers.Count);
            Log.Debug("Длина текста уведомления: {Length}", message.Length);

            List<NotificationRecord> records = [];
            foreach (INotifier notifier in this.notifiers)
            {
                try
                {
                    notifier.Send(user, message);
                }
                catch (ArgumentException exception)
                {
                    Log.Warning(
                        exception,
                        "Канал {Channel} отклонён для пользователя {UserId}",
                        notifier.ChannelName,
                        user.Id);
                    throw new ArgumentException(
                        $"Канал {notifier.ChannelName} отклонён для пользователя {user.Id}.",
                        exception);
                }
                catch (InvalidOperationException exception)
                {
                    Log.Error(
                        exception,
                        "Канал {Channel} не доставил уведомление пользователю {UserId}",
                        notifier.ChannelName,
                        user.Id);
                    throw new InvalidOperationException(
                        $"Канал {notifier.ChannelName} не доставил уведомление пользователю {user.Id}.",
                        exception);
                }

                records.Add(new NotificationRecord
                {
                    Channel = notifier.ChannelName,
                    UserName = user.Name,
                    Message = message,
                });
            }

            Log.Debug("Сформировано записей: {Count}", records.Count);
            return records;
        }
    }
}
