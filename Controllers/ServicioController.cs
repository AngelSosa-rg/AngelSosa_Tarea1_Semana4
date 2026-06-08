using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AngelSosa_Tarea4.Models;
using AngelSosa_Tarea4.Data;

public class ServicioController : Controller
{
    private readonly ApplicationDbContext _context;

    public ServicioController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Servicio
    public async Task<IActionResult> Index()
    {
        return View(await _context.Servicios
            .Include(s => s.Reserva)
            .ToListAsync());
    }

    // GET: Servicio/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var serviciomodel = await _context.Servicios
            .Include(s => s.Reserva)
            .FirstOrDefaultAsync(m => m.ServicioId == id);

        if (serviciomodel == null)
        {
            return NotFound();
        }

        return View(serviciomodel);
    }

    // GET: Servicio/Create
    public IActionResult Create()
    {
        ViewData["ReservaId"] = new SelectList(_context.Reservas, "ReservaId", "ReservaId");
        return View();
    }

    // POST: Servicio/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ServicioId,ReservaId,NombreServicio,Costo,FechaServicio")] ServicioModel serviciomodel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(serviciomodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["ReservaId"] = new SelectList(_context.Reservas, "ReservaId", "ReservaId", serviciomodel.ReservaId);
        return View(serviciomodel);
    }

    // GET: Servicio/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var serviciomodel = await _context.Servicios.FindAsync(id);

        if (serviciomodel == null)
        {
            return NotFound();
        }

        ViewData["ReservaId"] = new SelectList(_context.Reservas, "ReservaId", "ReservaId", serviciomodel.ReservaId);
        return View(serviciomodel);
    }

    // POST: Servicio/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ServicioId,ReservaId,NombreServicio,Costo,FechaServicio")] ServicioModel serviciomodel)
    {
        if (id != serviciomodel.ServicioId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(serviciomodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ServicioModelExists(serviciomodel.ServicioId))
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

        ViewData["ReservaId"] = new SelectList(_context.Reservas, "ReservaId", "ReservaId", serviciomodel.ReservaId);
        return View(serviciomodel);
    }

    // GET: Servicio/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var serviciomodel = await _context.Servicios
            .Include(s => s.Reserva)
            .FirstOrDefaultAsync(m => m.ServicioId == id);

        if (serviciomodel == null)
        {
            return NotFound();
        }

        return View(serviciomodel);
    }

    // POST: Servicio/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var serviciomodel = await _context.Servicios.FindAsync(id);

        if (serviciomodel != null)
        {
            _context.Servicios.Remove(serviciomodel);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool ServicioModelExists(int id)
    {
        return _context.Servicios.Any(e => e.ServicioId == id);
    }
}