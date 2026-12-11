// <copyright file="NotifierBase.cs" company="BarSU IST-41">
// Copyright (c) BarSU IST-41. Laboratory work, variant 7.
// </copyright>

namespace NotificationSystem.Notifiers
{
    using NotificationSystem.Abstractions;
    using NotificationSystem.Models;
    using Serilog;

    /// <summary>
    /// Общая проверка аргументов и логирование канала без записи секретов.
    /// </summary>
    public abstract class NotifierBase : INotifier
    {
        private readonly string endpoint;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotifierBase"/> class.
        /// </summary>
        /// <param name="endpoint">Адрес или ключ канала. В журнал не записывается.</param>
        /// <param name="channelName">Имя канала.</param>
        protected NotifierBase(string endpoint, string channelName)
        {
            if (string.IsNullOrWhiteSpace(endpoint))
            {
                throw new ArgumentException("Адрес канала не задан.", nameof(endpoint));
            }

            if (string.IsNullOrWhiteSpace(channelName))
            {
                throw new ArgumentException("Имя канала не задано.", nameof(channelName));
            }

            this.endpoint = endpoint;
            this.ChannelName = channelName;
        }

        /// <summary>
        /// Gets имя канала доставки.
        /// </summary>
        public string ChannelName { get; }

        /// <summary>
        /// Проверяет аргументы и фиксирует отправку в журнале.
        /// </summary>
        /// <param name="user">Получатель.</param>
        /// <param name="message">Текст уведомления.</param>
        public void Send(User user, string message)
        {
            ArgumentNullException.ThrowIfNull(user);
            if (string.IsNullOrWhiteSpace(message))
            {
                throw new ArgumentException("Текст уведомления не задан.", nameof(message));
            }

            Log.Debug(
                "Канал {Channel}: подготовка отправки пользователю {UserId}, конечная точка задана: {Configured}",
                this.ChannelName,
                user.Id,
                this.endpoint.Length > 0);

            try
            {
                if (user.Id < 0)
                {
                    throw new InvalidOperationException("Идентификатор получателя некорректен.");
                }

                Log.Information(
                    "Канал {Channel}: уведомление принято для пользователя {UserId}",
                    this.ChannelName,
                    user.Id);
            }
            catch (InvalidOperationException exception)
            {
                Log.Error(
                    exception,
                    "Канал {Channel}: сбой доставки пользователю {UserId}",
                    this.ChannelName,
                    user.Id);
                throw new InvalidOperationException(
                    $"Канал {this.ChannelName}: сбой доставки пользователю {user.Id}.",
                    exception);
            }
        }
    }
}
