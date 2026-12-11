// <copyright file="INotifier.cs" company="BarSU IST-41">
// Copyright (c) BarSU IST-41. Laboratory work, variant 7.
// </copyright>

namespace NotificationSystem.Abstractions
{
    using NotificationSystem.Models;

    /// <summary>
    /// Канал доставки уведомления. Основной модуль зависит только от этой абстракции.
    /// </summary>
    public interface INotifier
    {
        /// <summary>
        /// Gets имя канала доставки.
        /// </summary>
        string ChannelName { get; }

        /// <summary>
        /// Отправляет текст уведомления пользователю.
        /// </summary>
        /// <param name="user">Получатель.</param>
        /// <param name="message">Текст уведомления.</param>
        void Send(User user, string message);
    }
}
