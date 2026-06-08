using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AngelSosa_Tarea4.Models;
using AngelSosa_Tarea4.Data;

public class PagoController : Controller
{
    private readonly ApplicationDbContext _context;

    public PagoController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Pago
    public async Task<IActionResult> Index()
    {
        return View(await _context.Pagos
            .Include(p => p.Reserva)
            .ToListAsync());
    }

    // GET: Pago/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var pagomodel = await _context.Pagos
            .Include(p => p.Reserva)
            .FirstOrDefaultAsync(m => m.PagoId == id);

        if (pagomodel == null)
        {
            return NotFound();
        }

        return View(pagomodel);
    }

    // GET: Pago/Create
    public IActionResult Create()
    {
        ViewData["ReservaId"] = new SelectList(_context.Reservas, "ReservaId", "ReservaId");
        return View();
    }

    // POST: Pago/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("PagoId,ReservaId,Monto,MetodoPago,FechaPago")] PagoModel pagomodel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(pagomodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["ReservaId"] = new SelectList(_context.Reservas, "ReservaId", "ReservaId", pagomodel.ReservaId);
        return View(pagomodel);
    }

    // GET: Pago/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var pagomodel = await _context.Pagos.FindAsync(id);

        if (pagomodel == null)
        {
            return NotFound();
        }

        ViewData["ReservaId"] = new SelectList(_context.Reservas, "ReservaId", "ReservaId", pagomodel.ReservaId);
        return View(pagomodel);
    }

    // POST: Pago/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("PagoId,ReservaId,Monto,MetodoPago,FechaPago")] PagoModel pagomodel)
    {
        if (id != pagomodel.PagoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(pagomodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PagoModelExists(pagomodel.PagoId))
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

        ViewData["ReservaId"] = new SelectList(_context.Reservas, "ReservaId", "ReservaId", pagomodel.ReservaId);
        return View(pagomodel);
    }

    // GET: Pago/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var pagomodel = await _context.Pagos
            .Include(p => p.Reserva)
            .FirstOrDefaultAsync(m => m.PagoId == id);

        if (pagomodel == null)
        {
            return NotFound();
        }

        return View(pagomodel);
    }

    // POST: Pago/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var pagomodel = await _context.Pagos.FindAsync(id);

        if (pagomodel != null)
        {
            _context.Pagos.Remove(pagomodel);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool PagoModelExists(int id)
    {
        return _context.Pagos.Any(e => e.PagoId == id);
    }
}