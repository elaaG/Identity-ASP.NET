using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TP5Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context; 

    public AccountController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)    {
        _userManager = userManager;
        _context = context;
    }

    public IActionResult UserManagement()
    {
        var users = _userManager.Users.ToList();
        return View(users);
    }
    [Authorize]
    public IActionResult PanierParUser()
    {
        var currentUser = _userManager.GetUserId(User);

        var paniers = _context.Paniers
            .Include(p => p.Produit)
            .Where(p => p.UserID == currentUser)
            .ToList();

        return View(paniers);
    }
}
