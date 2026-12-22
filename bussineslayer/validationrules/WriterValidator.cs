using entity.conti;
using FluentValidation;

namespace bussineslayer.validationrules
{
    public class WriterValidator : AbstractValidator<writer>
    {
        public WriterValidator()
        {
            RuleFor(x => x.yazarName).NotEmpty().WithMessage("Ad soyad boş geçilemez.")
                .MinimumLength(2).WithMessage("Ad soyad en az 2 karakter olmalıdır.")
                .MaximumLength(50).WithMessage("Ad soyad en fazla 50 karakter olabilir.");

            RuleFor(x => x.writermail).NotEmpty().WithMessage("E-posta adresi boş geçilemez.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");
        }
    }

    /// <summary>Kayıt / şifre değişikliğinde düz metin şifre kuralları.</summary>
    public static class PasswordRules
    {
        public static string? Check(string? password)
        {
            if (string.IsNullOrWhiteSpace(password)) return "Şifre boş geçilemez.";
            if (password.Length < 6) return "Şifre en az 6 karakter olmalıdır.";
            if (!password.Any(char.IsUpper)) return "Şifre en az bir büyük harf içermelidir.";
            if (!password.Any(char.IsLower)) return "Şifre en az bir küçük harf içermelidir.";
            if (!password.Any(char.IsDigit)) return "Şifre en az bir rakam içermelidir.";
            return null;
        }
    }
}
