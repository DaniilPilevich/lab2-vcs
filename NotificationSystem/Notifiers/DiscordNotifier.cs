// <copyright file="DiscordNotifier.cs" company="BarSU IST-41">
// Copyright (c) BarSU IST-41. Laboratory work, variant 7.
// </copyright>

namespace NotificationSystem.Notifiers
{
    /// <summary>
    /// Дополнительный канал Discord из ветки feature/new-module.
    /// </summary>
    public sealed class DiscordNotifier : NotifierBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DiscordNotifier"/> class.
        /// </summary>
        /// <param name="webhookUrl">Адрес webhook. В журнал не записывается.</param>
        public DiscordNotifier(string webhookUrl)
            : base(webhookUrl, "DISCORD")
        {
        }
    }
}
