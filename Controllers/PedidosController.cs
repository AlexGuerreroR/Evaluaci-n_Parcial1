using GestionRestaurante.Datos;
using GestionRestaurante.Models;
using GestionRestaurante.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Controllers
{
 
public class PedidosController : Controller
{
    private readonly AppDbContext _context;
    public PedidosController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var lista = await _context.Pedidos
            .Include(p => p.Cliente)
            .AsNoTracking()
            .OrderByDescending(p => p.PedidoId)
            .ToListAsync();
        return View(lista);
    }

    public async Task<IActionResult> Details(int id)
    {
        var pedido = await _context.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Detalles).ThenInclude(d => d.Menu)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PedidoId == id);

        return pedido is null ? NotFound() : View(pedido);
    }

    public async Task<IActionResult> Create()
    {
        await CargarCombos();
        return View(new PedidoCreateVM { Items = new List<PedidoItemVM> { new() } });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PedidoCreateVM vm)
    {
      
        if (vm.Items is null || vm.Items.Count == 0)
            ModelState.AddModelError("", "Agrega al menos un ítem.");

        
        vm.Items = vm.Items.Where(i => i.MenuId > 0 && i.Cantidad > 0).ToList();

        if (!ModelState.IsValid)
        {
            await CargarCombos();
            return View(vm);
        }

      
        var menuIds = vm.Items.Select(i => i.MenuId).Distinct().ToList();
        var menus = await _context.Menus
            .Where(m => menuIds.Contains(m.MenuId) && m.Disponible)
            .ToDictionaryAsync(m => m.MenuId);

        if (menus.Count != menuIds.Count)
        {
            ModelState.AddModelError("", "Uno o más menús no están disponibles.");
            await CargarCombos();
            return View(vm);
        }

        var pedido = new Pedido
        {
            ClienteId = vm.ClienteId,
            Fecha = DateTime.UtcNow,
            Estado = EstadoPedido.Pendiente
        };

        decimal total = 0;
        foreach (var item in vm.Items)
        {
            var menu = menus[item.MenuId];
            var detalle = new PedidoDetalle
            {
                MenuId = item.MenuId,
                Cantidad = item.Cantidad,
                PrecioUnitario = menu.Precio,
                Subtotal = menu.Precio * item.Cantidad
            };
            total += detalle.Subtotal;
            pedido.Detalles.Add(detalle);
        }

        pedido.Total = total;

        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = pedido.PedidoId });
    }

    private async Task CargarCombos()
    {
        ViewBag.Clientes = new SelectList(
            await _context.Clientes.AsNoTracking().OrderBy(c => c.Nombre).ThenBy(c => c.Apellido).ToListAsync(),
            "ClienteId", "Email");

        ViewBag.Menus = new SelectList(
            await _context.Menus.AsNoTracking().Where(m => m.Disponible).OrderBy(m => m.Nombre).ToListAsync(),
            "MenuId", "Nombre");
    }


        // GET: /Pedidos/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Cliente)
                .FirstOrDefaultAsync(p => p.PedidoId == id);
            if (pedido == null) return NotFound();
            ViewBag.Clientes = new SelectList(await _context.Clientes.AsNoTracking().ToListAsync(), "ClienteId", "Email", pedido.ClienteId);
            return View(pedido);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Pedido model)
        {
            if (id != model.PedidoId) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewBag.Clientes = new SelectList(await _context.Clientes.AsNoTracking().ToListAsync(), "ClienteId", "Email", model.ClienteId);
                return View(model);
            }
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido == null) return NotFound();
            pedido.ClienteId = model.ClienteId;
            pedido.Estado = model.Estado;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: /Pedidos/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Cliente)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PedidoId == id);
            return pedido == null ? NotFound() : View(pedido);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido != null)
            {
                _context.Pedidos.Remove(pedido);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

    }

}