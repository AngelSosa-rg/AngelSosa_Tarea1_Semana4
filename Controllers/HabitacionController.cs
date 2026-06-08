using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AngelSosa_Tarea4.Models;
using AngelSosa_Tarea4.Data;

public class HabitacionController : Controller
{
    private readonly ApplicationDbContext _context;

    public HabitacionController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Habitacion
    public async Task<IActionResult> Index()
    {
        return View(await _context.Habitaciones.ToListAsync());
    }

    // GET: Habitacion/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var habitacionmodel = await _context.Habitaciones
            .FirstOrDefaultAsync(m => m.HabitacionId == id);

        if (habitacionmodel == null)
        {
            return NotFound();
        }

        return View(habitacionmodel);
    }

    // GET: Habitacion/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Habitacion/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("HabitacionId,Numero,Tipo,PrecioNoche,Estado")] HabitacionModel habitacionmodel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(habitacionmodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(habitacionmodel);
    }

    // GET: Habitacion/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var habitacionmodel = await _context.Habitaciones.FindAsync(id);

        if (habitacionmodel == null)
        {
            return NotFound();
        }

        return View(habitacionmodel);
    }

    // POST: Habitacion/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("HabitacionId,Numero,Tipo,PrecioNoche,Estado")] HabitacionModel habitacionmodel)
    {
        if (id != habitacionmodel.HabitacionId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(habitacionmodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HabitacionModelExists(habitacionmodel.HabitacionId))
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

        return View(habitacionmodel);
    }

    // GET: Habitacion/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var habitacionmodel = await _context.Habitaciones
            .FirstOrDefaultAsync(m => m.HabitacionId == id);

        if (habitacionmodel == null)
        {
            return NotFound();
        }

        return View(habitacionmodel);
    }

    // POST: Habitacion/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var habitacionmodel = await _context.Habitaciones.FindAsync(id);

        if (habitacionmodel != null)
        {
            _context.Habitaciones.Remove(habitacionmodel);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool HabitacionModelExists(int id)
    {
        return _context.Habitaciones.Any(e => e.HabitacionId == id);
    }
}