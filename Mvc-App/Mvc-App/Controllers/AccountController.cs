using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mvc_App.Data;
using Mvc_App.Models;
using System.Data.Entity.Core.Mapping;
using System.Security.Claims;
using System.Security.Principal;

namespace Mvc_App.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        //private readonly SignInManager<IdentityUser> _signInManager;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }
       
        public IActionResult Index()
        {
            return View();
        }

        //public IActionResult SignIn(string Username , string Password)
        //{
        //    if(Username == "Admin" && Password == "Pass")
        //    {
        //        return RedirectToAction("SignInWithModel", "Account");
        //    }

        //    @ViewBag.Error = "Invalid username or password";

        //    return View();
        //}

        //[HttpGet]
        //public IActionResult SignInWithModel() => View();

        [HttpGet]
        public IActionResult SignInWithModel()
        {
            return View();
        }
        public async Task<IActionResult> SignInWithModel(SignInWithModel model)
        {
            if (ModelState.IsValid)
            {

                var user = _context.Set<UserSignInResult>().FromSqlRaw("exec Usp_GetUserByEmail @email = {0}", model.EmailAddress)
                    .AsEnumerable().FirstOrDefault();

                if (user != null && BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.EmailAddress),
                    };
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Invalid username or password");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Register model)
        {
            if (ModelState.IsValid)
            {

                var plainPassword = model.PasswordHash;

                var Password = model.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.PasswordHash);

                //var result = _context.Database.ExecuteSqlRaw(
                //    "exec Usp_AddUser @Username = {0}, @Password = {1}, @Email= {2}, @Address= {3}, @City= {4}, @State= {5}, @Pincode= {6}",
                //    model.Username, Password, model.EmailAddress, model.Address, model.City, model.State, model.ZipCode
                //);
                var result = _context.Set<ProcResult>().FromSqlRaw("exec Usp_AddUser @Username = {0}, @Password = {1}, @Email= {2}, @Address= {3}, @City= {4}, @State= {5}, @Pincode= {6},@plainPassword= {7}",
                    model.Username, Password, model.EmailAddress, model.Address, model.City, model.State, model.ZipCode, plainPassword
                )
                .AsEnumerable()
                .FirstOrDefault()?.Result;

                if (result != 0)
                {
                    TempData["SuccessMessage"] = "Registration Successful!";
                    return RedirectToAction("Register");
                    //return RedirectToAction("Index", "Home");

                }
                else
                {
                    ModelState.AddModelError("", "Email is Already exists");
                }

            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignOut()
        {
            //await _signInManager.SignOutAsync();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

    }
}
