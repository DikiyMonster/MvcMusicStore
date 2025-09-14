//using Microsoft.AspNetCore.Identity;
//using System.Text.RegularExpressions;

//namespace MvcMusicStore.Models
//{
//    public class CustomPasswordValidator : IPasswordValidator<User>
//    {
//        public int RequiredLength { get; set; } // минимальная длина

//        public CustomPasswordValidator(int length)
//        {
//            RequiredLength = length;
//        }

//        public Task<IdentityResult> ValidateAsync(UserManager<User> manager, User user, string password)
//        {
//            List<IdentityError> errors = new List<IdentityError>();

//            if (String.IsNullOrEmpty(password) || password.Length < RequiredLength)
//            {
//                errors.Add(new IdentityError
//                {
//                    Description = $"Минимальная длина пароля равна {RequiredLength}"
//                });
//            }
//            string upperCasePattern = "[A-Z]"; // хотя бы одна заглавная буква
//            string lowerCasePattern = "[a-z]"; // хотя бы одна строчная буква
//            string digitPattern = "[0-9]"; // хотя бы одна цифра
//            string specialCharPattern = "[!@#$%^&*(),.?\":{}|<>]"; // хотя бы один специальный символ

//            // Проверка на наличие хотя бы одной заглавной буквы
//            if (!Regex.IsMatch(password, upperCasePattern))
//            {
//                errors.Add(new IdentityError
//                {
//                    Description = "Пароль должен содержать хотя бы одну заглавную букву"
//                });
//            }

//            // Проверка на наличие хотя бы одной строчной буквы
//            if (!Regex.IsMatch(password, lowerCasePattern))
//            {
//                errors.Add(new IdentityError
//                {
//                    Description = "Пароль должен содержать хотя бы одну строчную букву"
//                });
//            }

//            // Проверка на наличие хотя бы одной цифры
//            if (!Regex.IsMatch(password, digitPattern))
//            {
//                errors.Add(new IdentityError
//                {
//                    Description = "Пароль должен содержать хотя бы одну цифру"
//                });
//            }

//            // Проверка на наличие хотя бы одного специального символа
//            if (!Regex.IsMatch(password, specialCharPattern))
//            {
//                errors.Add(new IdentityError
//                {
//                    Description = "Пароль должен содержать хотя бы один специальный символ"
//                });
//            }

//            return Task.FromResult(errors.Count == 0 ?
//                IdentityResult.Success : IdentityResult.Failed(errors.ToArray()));
//        }
//    }
//}
