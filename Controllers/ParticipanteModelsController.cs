
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEventosDeportivos.Models;
using SistemaEventosDeportivos.Data;

public class ParticipanteModelsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ParticipanteModelsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: PARTICIPANTEMODELS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Participantes.ToListAsync());
    }

    // GET: PARTICIPANTEMODELS/Details/5
    public async Task<IActionResult> Details(int? participante_id)
    {
        if (participante_id == null)
        {
            return NotFound();
        }

        var participantemodel = await _context.Participantes
            .FirstOrDefaultAsync(m => m.participante_id == participante_id);
        if (participantemodel == null)
        {
            return NotFound();
        }

        return View(participantemodel);
    }

    // GET: PARTICIPANTEMODELS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PARTICIPANTEMODELS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("participante_id,nombre,apellido,email,telefono")] ParticipanteModel participantemodel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(participantemodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(participantemodel);
    }

    // GET: PARTICIPANTEMODELS/Edit/5
    public async Task<IActionResult> Edit(int? participante_id)
    {
        if (participante_id == null)
        {
            return NotFound();
        }

        var participantemodel = await _context.Participantes.FindAsync(participante_id);
        if (participantemodel == null)
        {
            return NotFound();
        }
        return View(participantemodel);
    }

    // POST: PARTICIPANTEMODELS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? participante_id, [Bind("participante_id,nombre,apellido,email,telefono")] ParticipanteModel participantemodel)
    {
        if (participante_id != participantemodel.participante_id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(participantemodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ParticipanteModelExists(participantemodel.participante_id))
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
        return View(participantemodel);
    }

    // GET: PARTICIPANTEMODELS/Delete/5
    public async Task<IActionResult> Delete(int? participante_id)
    {
        if (participante_id == null)
        {
            return NotFound();
        }

        var participantemodel = await _context.Participantes
            .FirstOrDefaultAsync(m => m.participante_id == participante_id);
        if (participantemodel == null)
        {
            return NotFound();
        }

        return View(participantemodel);
    }

    // POST: PARTICIPANTEMODELS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? participante_id)
    {
        var participantemodel = await _context.Participantes.FindAsync(participante_id);
        if (participantemodel != null)
        {
            _context.Participantes.Remove(participantemodel);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ParticipanteModelExists(int? participante_id)
    {
        return _context.Participantes.Any(e => e.participante_id == participante_id);
    }
}
