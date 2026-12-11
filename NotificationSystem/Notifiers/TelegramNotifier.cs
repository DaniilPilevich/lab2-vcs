// <copyright file="TelegramNotifier.cs" company="BarSU IST-41">
// Copyright (c) BarSU IST-41. Laboratory work, variant 7.
// </copyright>

namespace NotificationSystem.Notifiers
{
    /// <summary>
    /// Канал Telegram. Подключается без изменения NotificationService.
    /// </summary>
    public sealed class TelegramNotifier : NotifierBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TelegramNotifier"/> class.
        /// </summary>
        /// <param name="botToken">Токен бота. В журнал не записывается.</param>
        public TelegramNotifier(string botToken)
            : base(botToken, "TELEGRAM")
        {
        }
    }
}
