using EShop.Models;
using EShop.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public IActionResult Index()
        {
            var users = _userManager.Users.ToList();
            return View(users);
        }

        public IActionResult RoleManagement(string id)
        {
            var user = _userManager.FindByIdAsync(id).Result;
            var roles = _userManager.GetRolesAsync(user).Result;

            ViewBag.Roles = roles.FirstOrDefault();
            return View(user);
        }


        [HttpPost]
        public IActionResult UpdateRole(string userId, string role)
        {
            var user = _userManager.FindByIdAsync(userId).Result;

            var oldRoles = _userManager.GetRolesAsync(user).Result;

            _userManager.RemoveFromRolesAsync(user, oldRoles).Wait();

            _userManager.AddToRoleAsync(user, role).Wait();

            return RedirectToAction("RoleManagement", new { id = userId });
        }

        public IActionResult LockUnlock(string id)
        {
            var user = _userManager.FindByIdAsync(id).Result;

            if(user.LockoutEnd != null && user.LockoutEnd > DateTime.Now)
            {
                user.LockoutEnd = DateTimeOffset.Now;
            }
            else
            {
                user.LockoutEnd = DateTimeOffset.Now.AddYears(1000);
            }
            _userManager.UpdateAsync(user).Wait();
            return RedirectToAction("Index");
        }



    }
}
