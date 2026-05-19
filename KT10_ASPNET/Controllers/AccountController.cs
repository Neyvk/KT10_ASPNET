using KT10_ASPNET.Data;
using KT10_ASPNET.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace KT10_ASPNET.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Username))
            {
                ModelState.AddModelError(
                    "Username",
                    "Введите имя");
            }
            else if (user.Username.Length < 3)
            {
                ModelState.AddModelError(
                    "Username",
                    "Минимум 3 символа");
            }
            else if (!Regex.IsMatch(user.Username,
                     @"^[a-zA-Zа-яА-Я]+$"))
            {
                ModelState.AddModelError(
                    "Username",
                    "Только буквы");
            }
            if (string.IsNullOrWhiteSpace(user.Email))
            {
                ModelState.AddModelError(
                    "Email",
                    "Введите email");
            }
            else if (!user.Email.Contains("@") ||
                     !user.Email.Contains("."))
            {
                ModelState.AddModelError(
                    "Email",
                    "Некорректный email");
            }



            if (string.IsNullOrWhiteSpace(user.Password))
            {
                ModelState.AddModelError(
                    "Password",
                    "Введите пароль");
            }
            else if (user.Password.Length < 8)
            {
                ModelState.AddModelError(
                    "Password",
                    "Минимум 8 символов");
            }
            else if (!Regex.IsMatch(user.Password,
                     @"^(?=.*[A-Za-z])(?=.*\d).+$"))
            {
                ModelState.AddModelError(
                    "Password",
                    "Пароль должен содержать буквы и цифры");
            }



            if (user.Password != user.ConfirmPassword)
            {
                ModelState.AddModelError(
                    "ConfirmPassword",
                    "Пароли не совпадают");
            }


            if (!ModelState.IsValid)
            {
                return View(user);
            }


            UserMemory.Users.Add(user);

            ViewBag.Message = "Регистрация успешна!";

            return View();
        }
    }
}
