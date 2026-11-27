using System.Security.Claims;
using AutenticacionSegura.Business.Interfaces;
using AutenticacionSegura.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutenticacionSegura.Web.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminController : Controller
{
    private readonly IUserService _userService;
    private readonly ILogger<AdminController> _logger;

    public AdminController(IUserService userService, ILogger<AdminController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    // GET: /Admin
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var usersDto = await _userService.GetAllUsersAsync();

        var viewModel = new AdminIndexViewModel
        {
            Users = usersDto.Select(u => new UserItemViewModel
            {
                Id = u.Id,
                Email = u.Email,
                NombreCompleto = u.NombreCompleto,
                FechaRegistro = u.FechaRegistro,
                EstaActivo = u.EstaActivo,
                IsLockedOut = u.IsLockedOut,
                LockoutEnd = u.LockoutEnd,
                Roles = u.Roles
            }).ToList()
        };

        return View(viewModel);
    }

    // POST: /Admin/ToggleStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(ToggleUserStatusViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Datos inválidos para cambiar estado.";
            return RedirectToAction(nameof(Index));
        }

        var currentAdminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var result = await _userService.ToggleUserStatusAsync(model.UserId, currentAdminId);

        if (result.Success)
        {
            TempData["SuccessMessage"] = result.Message;
        }
        else
        {
            TempData["ErrorMessage"] = string.Join(" ", result.Errors);
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/ChangeRole
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(ChangeUserRoleViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Datos incompletos para actualizar el rol.";
            return RedirectToAction(nameof(Index));
        }

        var currentAdminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var result = await _userService.ChangeUserRoleAsync(model.UserId, model.NewRole, currentAdminId);

        if (result.Success)
        {
            TempData["SuccessMessage"] = result.Message;
        }
        else
        {
            TempData["ErrorMessage"] = string.Join(" ", result.Errors);
        }

        return RedirectToAction(nameof(Index));
    }
}
