// <copyright file="PushNotifier.cs" company="BarSU IST-41">
// Copyright (c) BarSU IST-41. Laboratory work, variant 7.
// </copyright>

namespace NotificationSystem.Notifiers
{
    /// <summary>
    /// Канал push-уведомлений.
    /// </summary>
    public sealed class PushNotifier : NotifierBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PushNotifier"/> class.
        /// </summary>
        /// <param name="firebaseKey">Ключ поставщика push. В журнал не записывается.</param>
        public PushNotifier(string firebaseKey)
            : base(firebaseKey, "PUSH")
        {
        }
    }
}
