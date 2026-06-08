using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AngelSosa_Tarea4.Models;
using AngelSosa_Tarea4.Data;

public class ReservaController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReservaController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Reserva
    public async Task<IActionResult> Index()
    {
        return View(await _context.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.Habitacion)
            .ToListAsync());
    }

    // GET: Reserva/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reservamodel = await _context.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.Habitacion)
            .FirstOrDefaultAsync(m => m.ReservaId == id);

        if (reservamodel == null)
        {
            return NotFound();
        }

        return View(reservamodel);
    }

    // GET: Reserva/Create
    public IActionResult Create()
    {
        ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "Nombre");
        ViewData["HabitacionId"] = new SelectList(_context.Habitaciones, "HabitacionId", "Numero");
        return View();
    }

    // POST: Reserva/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ReservaId,ClienteId,HabitacionId,FechaEntrada,FechaSalida")] ReservaModel reservamodel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(reservamodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "Nombre", reservamodel.ClienteId);
        ViewData["HabitacionId"] = new SelectList(_context.Habitaciones, "HabitacionId", "Numero", reservamodel.HabitacionId);
        return View(reservamodel);
    }

    // GET: Reserva/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reservamodel = await _context.Reservas.FindAsync(id);

        if (reservamodel == null)
        {
            return NotFound();
        }

        ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "Nombre", reservamodel.ClienteId);
        ViewData["HabitacionId"] = new SelectList(_context.Habitaciones, "HabitacionId", "Numero", reservamodel.HabitacionId);
        return View(reservamodel);
    }

    // POST: Reserva/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ReservaId,ClienteId,HabitacionId,FechaEntrada,FechaSalida")] ReservaModel reservamodel)
    {
        if (id != reservamodel.ReservaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(reservamodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReservaModelExists(reservamodel.ReservaId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Index));
        }

        ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "Nombre", reservamodel.ClienteId);
        ViewData["HabitacionId"] = new SelectList(_context.Habitaciones, "HabitacionId", "Numero", reservamodel.HabitacionId);
        return View(reservamodel);
    }

    // GET: Reserva/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reservamodel = await _context.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.Habitacion)
            .FirstOrDefaultAsync(m => m.ReservaId == id);

        if (reservamodel == null)
        {
            return NotFound();
        }

        return View(reservamodel);
    }

    // POST: Reserva/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var reservamodel = await _context.Reservas.FindAsync(id);

        if (reservamodel != null)
        {
            _context.Reservas.Remove(reservamodel);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool ReservaModelExists(int id)
    {
        return _context.Reservas.Any(e => e.ReservaId == id);
    }
}