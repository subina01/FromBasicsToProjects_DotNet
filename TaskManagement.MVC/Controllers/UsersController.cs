using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.MVC.Controllers;
[Authorize]
public class UsersController : Controller
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty);
            var userProfile = await _userService.GetProfileAsync(userId, CancellationToken.None);

            return View(userProfile);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading user profile");
            TempData["ErrorMessage"] = "Failed to load profile";
            return RedirectToAction("Index", "Home");
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        try
        {
            var users = await _userService.GetActiveUsersAsync(CancellationToken.None);
            return View(users);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading users");
            TempData["ErrorMessage"] = "Failed to load users";
            return View(new List<Application.DTOs.User.UserDto>());
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Details(Guid id)
    {
        try
        {
            var userProfile = await _userService.GetProfileAsync(id, CancellationToken.None);
            return View("Profile", userProfile);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading user details");
            TempData["ErrorMessage"] = "User not found";
            return RedirectToAction(nameof(Index));
        }
    }
}