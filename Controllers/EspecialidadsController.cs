
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmileTech.Models;
using SmileTech.Data;
using SmileTech.Repository;

public class EspecialidadsController : Controller
    
{
    private readonly EspecialidadRepository _repo;
    private readonly AppDbContext _context;

    public EspecialidadsController(AppDbContext context, EspecialidadRepository repo)
    {
        _repo = repo;
        _context = context;
    }

    // GET: ESPECIALIDADS
    public async Task<IActionResult> Index(int page = 1)
    {
        int pageSize = 5; // Número de elementos por página
        var (especialidad, totalRegistros) = await _repo.ObtenerEspecilaidadPaginadosSP(page, pageSize);
        ViewBag.PaginaActual = page;
        ViewBag.TotalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize);
        return View(especialidad);

    }

    // GET: ESPECIALIDADS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var especialidad = await _context.Especialidades
            .FirstOrDefaultAsync(m => m.Id == id);
        if (especialidad == null)
        {
            return NotFound();
        }

        return View(especialidad);
    }

    // GET: ESPECIALIDADS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ESPECIALIDADS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nombre,Descripcion,Activo,Odontologos")] Especialidad especialidad)
    {
        if (ModelState.IsValid)
        {
            _context.Add(especialidad);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(especialidad);
    }

    // GET: ESPECIALIDADS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var especialidad = await _context.Especialidades.FindAsync(id);
        if (especialidad == null)
        {
            return NotFound();
        }
        return View(especialidad);
    }

    // POST: ESPECIALIDADS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nombre,Descripcion,Activo,Odontologos")] Especialidad especialidad)
    {
        if (id != especialidad.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(especialidad);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EspecialidadExists(especialidad.Id))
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
        return View(especialidad);
    }

    // GET: ESPECIALIDADS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var especialidad = await _context.Especialidades
            .FirstOrDefaultAsync(m => m.Id == id);
        if (especialidad == null)
        {
            return NotFound();
        }

        return View(especialidad);
    }

    // POST: ESPECIALIDADS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var especialidad = await _context.Especialidades.FindAsync(id);
        if (especialidad != null)
        {
            _context.Especialidades.Remove(especialidad);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EspecialidadExists(int? id)
    {
        return _context.Especialidades.Any(e => e.Id == id);
    }
}
