using GestionRestaurante.Datos;
using GestionRestaurante.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Controllers
{


public class ClientesController : Controller
{
    private readonly AppDbContext _context;
    public ClientesController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index()
        => View(await _context.Clientes.AsNoTracking().ToListAsync());

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cliente cliente)
    {
        if (!ModelState.IsValid) return View(cliente);
        _context.Add(cliente);
        try
        {
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("Email", "El email ya existe.");
            return View(cliente);
        }
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var cliente = await _context.Clientes.FindAsync(id);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Cliente cliente)
    {
        if (id != cliente.ClienteId) return NotFound();
        if (!ModelState.IsValid) return View(cliente);

        _context.Update(cliente);
        try
        {
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("Email", "El email ya existe.");
            return View(cliente);
        }
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var cliente = await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.ClienteId == id);
        return cliente is null ? NotFound() : View(cliente);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var cliente = await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.ClienteId == id);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente is not null)
        {
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}

}