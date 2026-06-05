
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEventosDeportivos.Models;
using SistemaEventosDeportivos.Data;

public class EventoModelsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EventoModelsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: EVENTOMODELS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Eventos.ToListAsync());
    }

    // GET: EVENTOMODELS/Details/5
    public async Task<IActionResult> Details(int? evento_id)
    {
        if (evento_id == null)
        {
            return NotFound();
        }

        var eventomodel = await _context.Eventos
            .FirstOrDefaultAsync(m => m.evento_id == evento_id);
        if (eventomodel == null)
        {
            return NotFound();
        }

        return View(eventomodel);
    }

    // GET: EVENTOMODELS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: EVENTOMODELS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("evento_id,nombre,fecha,ubicacion,descripcion")] EventoModel eventomodel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(eventomodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(eventomodel);
    }

    // GET: EVENTOMODELS/Edit/5
    public async Task<IActionResult> Edit(int? evento_id)
    {
        if (evento_id == null)
        {
            return NotFound();
        }

        var eventomodel = await _context.Eventos.FindAsync(evento_id);
        if (eventomodel == null)
        {
            return NotFound();
        }
        return View(eventomodel);
    }

    // POST: EVENTOMODELS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? evento_id, [Bind("evento_id,nombre,fecha,ubicacion,descripcion")] EventoModel eventomodel)
    {
        if (evento_id != eventomodel.evento_id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(eventomodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EventoModelExists(eventomodel.evento_id))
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
        return View(eventomodel);
    }

    // GET: EVENTOMODELS/Delete/5
    public async Task<IActionResult> Delete(int? evento_id)
    {
        if (evento_id == null)
        {
            return NotFound();
        }

        var eventomodel = await _context.Eventos
            .FirstOrDefaultAsync(m => m.evento_id == evento_id);
        if (eventomodel == null)
        {
            return NotFound();
        }

        return View(eventomodel);
    }

    // POST: EVENTOMODELS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? evento_id)
    {
        var eventomodel = await _context.Eventos.FindAsync(evento_id);
        if (eventomodel != null)
        {
            _context.Eventos.Remove(eventomodel);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EventoModelExists(int? evento_id)
    {
        return _context.Eventos.Any(e => e.evento_id == evento_id);
    }
}
