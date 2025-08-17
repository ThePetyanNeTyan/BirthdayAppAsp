using BirthdayApp.Db;
using BirthdayApp.Db.Models;
using BirthdayAppAsp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace BirthdayAppAsp.Controllers
{
    public class BaseController(IUsersRepository usersRepository) : Controller
    {
        private readonly IUsersRepository _usersRepository = usersRepository ?? throw new ArgumentNullException(nameof(usersRepository));

        public async Task<IActionResult> Index()
        {
            var users = await _usersRepository.GetAllUsers();
            if (users != null)
                return View(users);
            return View();
        }

        public async Task<IActionResult> BirthToday()
        {
            var users = await _usersRepository.GetUsersWithBirth();
            if (users != null)
                return View(users);
            return View();
        }

        public async Task<IActionResult> UpdateUserView(int userId)
        {
            var users = await _usersRepository.GetAllUsers();
            var user = users.FirstOrDefault(u => u.Id == userId);

            if (user == null)
            {
                return NotFound();
            }

            var userViewModel = new UserViewModel
            {
                Id = user.Id,
                Name = user.Name,
                LastName = user.LastName,
                Birthday = user.Birthday.ToLocalTime()
            };

            return View("UpdateUserView", userViewModel);
        }

        public async Task<IActionResult> AddUserView()
        {
            return View("AddUserView");
        }

        [HttpPost]
        public async Task<IActionResult> Add(UserViewModel user)
        {
            var userDb = new User(user.Id, user.Name, user.LastName, user.Birthday.ToUniversalTime());
            await _usersRepository.Add(userDb);

            return RedirectToAction("Index", "Base");
        }

        public async Task<IActionResult> DeleteUser(int userId)
        {
            await _usersRepository.Delete(userId);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(UserViewModel user)
        {
            var userDb = new User(user.Id, user.Name, user.LastName, user.Birthday.ToUniversalTime());
            await _usersRepository.Update(userDb);

            return RedirectToAction("Index", "Base");
        }
    }
}