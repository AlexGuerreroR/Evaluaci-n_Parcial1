using GestionRestaurante.Datos;
using GestionRestaurante.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Controllers
{

public class MenusController : Controller
{
    private readonly AppDbContext _context;
    public MenusController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index()
        => View(await _context.Menus.AsNoTracking().ToListAsync());

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Menu menu)
    {
        if (!ModelState.IsValid) return View(menu);
        _context.Add(menu);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var menu = await _context.Menus.FindAsync(id);
        return menu is null ? NotFound() : View(menu);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Menu menu)
    {
        if (id != menu.MenuId) return NotFound();
        if (!ModelState.IsValid) return View(menu);

        _context.Update(menu);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var menu = await _context.Menus.AsNoTracking().FirstOrDefaultAsync(m => m.MenuId == id);
        return menu is null ? NotFound() : View(menu);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var menu = await _context.Menus.AsNoTracking().FirstOrDefaultAsync(m => m.MenuId == id);
        return menu is null ? NotFound() : View(menu);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var menu = await _context.Menus.FindAsync(id);
        if (menu is not null)
        {
            _context.Menus.Remove(menu);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}

}