// <copyright file="User.cs" company="BarSU IST-41">
// Copyright (c) BarSU IST-41. Laboratory work, variant 7.
// </copyright>

namespace NotificationSystem.Models
{
    /// <summary>
    /// Получатель уведомления.
    /// </summary>
    public sealed class User
    {
        /// <summary>
        /// Gets идентификатор пользователя.
        /// </summary>
        public int Id { get; init; }

        /// <summary>
        /// Gets отображаемое имя.
        /// </summary>
        public string Name { get; init; } = string.Empty;

        /// <summary>
        /// Gets адрес электронной почты.
        /// </summary>
        public string Email { get; init; } = string.Empty;

        /// <summary>
        /// Gets номер телефона.
        /// </summary>
        public string Phone { get; init; } = string.Empty;
    }
}
