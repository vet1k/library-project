using System.Web.Mvc;
using System.Web.Security;

namespace Library.Controllers
{
    public class AccountController : Controller
    {
        // Список користувачів (замість бази даних)
        // В реальному проекті користувачі зберігались би у БД
        private static readonly string[,] users = new string[,]
        {
            { "admin", "admin123", "Admin" },
            { "user", "user123", "User" }
        };

        // GET: /Account/Login
        // Відкриває форму входу
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            // Зберігаємо URL куди повернутись після входу
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: /Account/Login
        // Перевіряє логін і пароль
        [HttpPost]
        [AllowAnonymous]
        public ActionResult Login(string username, string password, string returnUrl)
        {
            // Перевіряємо чи є такий користувач
            string role = null;
            for (int i = 0; i < users.GetLength(0); i++)
            {
                if (users[i, 0] == username && users[i, 1] == password)
                {
                    role = users[i, 2];
                    break;
                }
            }

            if (role != null)
            {
                // Створюємо cookie аутентифікації
                FormsAuthentication.SetAuthCookie(username, false);

                // Зберігаємо роль у сесії
                Session["Role"] = role;
                Session["Username"] = username;

                // Повертаємось на попередню сторінку або на головну
                if (!string.IsNullOrEmpty(returnUrl))
                    return Redirect(returnUrl);
                return RedirectToAction("Index", "Home");
            }

            // Якщо логін невірний — показуємо помилку
            ViewBag.Error = "Невірний логін або пароль";
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // GET: /Account/Logout
        // Виходить з системи
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Login");
        }

        // GET: /Account/AccessDenied
        // Сторінка помилки доступу
        [AllowAnonymous]
        public ActionResult AccessDenied()
        {
            return View();
        }
    }
}