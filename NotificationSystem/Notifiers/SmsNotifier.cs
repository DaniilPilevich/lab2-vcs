// <copyright file="SmsNotifier.cs" company="BarSU IST-41">
// Copyright (c) BarSU IST-41. Laboratory work, variant 7.
// </copyright>

namespace NotificationSystem.Notifiers
{
    /// <summary>
    /// Канал SMS.
    /// </summary>
    public sealed class SmsNotifier : NotifierBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SmsNotifier"/> class.
        /// </summary>
        /// <param name="apiGateway">Адрес SMS-шлюза.</param>
        public SmsNotifier(string apiGateway)
            : base(apiGateway, "SMS")
        {
        }
    }
}
