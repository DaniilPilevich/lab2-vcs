// <copyright file="UserValidator.cs" company="BarSU IST-41">
// Copyright (c) BarSU IST-41. Laboratory work, variant 7.
// </copyright>

namespace NotificationSystem.Validation
{
    using FluentValidation;
    using NotificationSystem.Models;

    /// <summary>
    /// Проверяет обязательные поля получателя перед рассылкой.
    /// </summary>
    public sealed class UserValidator : AbstractValidator<User>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserValidator"/> class.
        /// </summary>
        public UserValidator()
        {
            this.RuleFor(user => user.Name).NotEmpty();
            this.RuleFor(user => user.Email).NotEmpty().EmailAddress();
            this.RuleFor(user => user.Phone).NotEmpty().MinimumLength(7);
        }
    }
}
