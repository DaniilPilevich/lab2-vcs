// <copyright file="LoggerConfig.cs" company="BarSU IST-41">
// Copyright (c) BarSU IST-41. Laboratory work, variant 7.
// </copyright>

namespace NotificationSystem.Logging
{
    using System.IO;
    using Serilog;
    using Serilog.Events;

    /// <summary>
    /// Настройка Serilog: консоль уровня Information и файл уровня Debug.
    /// </summary>
    public static class LoggerConfig
    {
        private const long TenMegabytes = 10 * 1024 * 1024;

        /// <summary>
        /// Подключает консольный и файловый приёмники.
        /// </summary>
        public static void Initialize()
        {
            Directory.CreateDirectory("logs");

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console(
                    restrictedToMinimumLevel: LogEventLevel.Information,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} | {Level:u8} | {Message:lj}{NewLine}{Exception}")
                .WriteTo.File(
                    path: Path.Combine("logs", "app.log"),
                    restrictedToMinimumLevel: LogEventLevel.Debug,
                    rollOnFileSizeLimit: true,
                    fileSizeLimitBytes: TenMegabytes,
                    retainedFileCountLimit: 7,
                    retainedFileTimeLimit: TimeSpan.FromDays(7),
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} | {Level:u8} | {Message:lj}{NewLine}{Exception}")
                .CreateLogger();

            Log.Information("Logger initialized");
        }
    }
}
