// <copyright file="AppLogger.cs" company="BarSU IST-41">
// Copyright (c) BarSU IST-41. Laboratory work, variant 7.
// </copyright>

namespace NotificationSystem.Logging
{
    using Serilog;

    /// <summary>
    /// Обёртка над Serilog для сообщений приложения.
    /// </summary>
    public static class AppLogger
    {
        /// <summary>
        /// Пишет отладочное сообщение.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public static void Debug(string message)
        {
            Log.Debug("[AppLogger] {Message}", message);
        }

        /// <summary>
        /// Пишет информационное сообщение.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public static void Info(string message)
        {
            Log.Information("[AppLogger] {Message}", message);
        }

        /// <summary>
        /// Пишет предупреждение.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public static void Warning(string message)
        {
            Log.Warning("[AppLogger] {Message}", message);
        }

        /// <summary>
        /// Пишет ошибку вместе с исключением.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="exception">Перехваченное исключение.</param>
        public static void Error(string message, Exception exception)
        {
            Log.Error(exception, "[AppLogger] {Message}", message);
        }
    }
}
