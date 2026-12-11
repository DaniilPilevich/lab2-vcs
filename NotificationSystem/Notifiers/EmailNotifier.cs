// <copyright file="EmailNotifier.cs" company="BarSU IST-41">
// Copyright (c) BarSU IST-41. Laboratory work, variant 7.
// </copyright>

namespace NotificationSystem.Notifiers
{
    /// <summary>
    /// Канал электронной почты.
    /// </summary>
    public sealed class EmailNotifier : NotifierBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EmailNotifier"/> class.
        /// </summary>
        /// <param name="smtpServer">Адрес SMTP-сервера.</param>
        public EmailNotifier(string smtpServer)
            : base(smtpServer, "EMAIL")
        {
        }
    }
}
