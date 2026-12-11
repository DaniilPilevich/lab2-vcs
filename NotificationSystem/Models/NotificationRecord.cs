// <copyright file="NotificationRecord.cs" company="BarSU IST-41">
// Copyright (c) BarSU IST-41. Laboratory work, variant 7.
// </copyright>

namespace NotificationSystem.Models
{
    /// <summary>
    /// Факт отправки уведомления через один канал.
    /// </summary>
    public sealed class NotificationRecord
    {
        /// <summary>
        /// Gets имя канала.
        /// </summary>
        public required string Channel { get; init; }

        /// <summary>
        /// Gets имя получателя.
        /// </summary>
        public required string UserName { get; init; }

        /// <summary>
        /// Gets текст уведомления.
        /// </summary>
        public required string Message { get; init; }

        /// <summary>
        /// Gets момент отправки.
        /// </summary>
        public DateTime SentAt { get; init; } = DateTime.Now;
    }
}
