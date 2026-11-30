
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmileTech.Models;
using SmileTech.Data;
using SmileTech.Repository;

public class CitasController : Controller
{
    private readonly AppDbContext _context;

    private readonly CitaRepository _repo;

    public CitasController(AppDbContext context, CitaRepository repo)
    {
        _context = context;
        _repo = repo;
    }

    // GET: CITAS
    public async Task<IActionResult> Index(int page = 1, string buscar = null, string estado = null)
    {
        int pageSize = 5; // Número de elementos por página
        var (citas, totalRegistros) = await _repo.ObtenerCitasPaginadosSP(page, pageSize, buscar, estado);
        ViewBag.PaginaActual = page;
        ViewBag.TotalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize);
        ViewBag.Buscar = buscar;
        ViewBag.Estado = estado;
        ViewBag.TotalRegistros = totalRegistros;
        return View(citas);
    }

    // GET: CITAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _context.Citas
            .Include(c => c.Paciente)
            .Include(c => c.Odontologo)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (cita == null)
        {
            return NotFound();
        }

        return View(cita);
    }

    // GET: CITAS/Create
    public IActionResult Create()
    {
        CargarSelects();
        return View();
    }

    // POST: CITAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,PacienteId,OdontologoId,FechaHora,DuracionMinutos,Estado,Motivo,Observaciones,FechaCreacion,FechaModificacion,Activo")] Cita cita)
    {
        if (ModelState.IsValid)
        {
            _context.Add(cita);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        CargarSelects(cita);
        return View(cita);
    }

    // GET: CITAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _context.Citas.FindAsync(id);
        if (cita == null)
        {
            return NotFound();
        }
        CargarSelects(cita);
        return View(cita);
    }

    // POST: CITAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,PacienteId,OdontologoId,FechaHora,DuracionMinutos,Estado,Motivo,Observaciones,FechaCreacion,FechaModificacion,Activo")] Cita cita)
    {
        if (id != cita.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                cita.FechaModificacion = DateTime.Now;
                _context.Update(cita);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CitaExists(cita.Id))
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
        CargarSelects(cita);
        return View(cita);
    }

    // GET: CITAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _context.Citas
            .Include(c => c.Paciente)
            .Include(c => c.Odontologo)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (cita == null)
        {
            return NotFound();
        }

        return View(cita);
    }

    // POST: CITAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var cita = await _context.Citas.FindAsync(id);
        if (cita != null)
        {
            _context.Citas.Remove(cita);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CitaExists(int? id)
    {
        return _context.Citas.Any(e => e.Id == id);
    }

    // Combos de pacientes, odontólogos y estados
    private void CargarSelects(Cita cita = null)
    {
        ViewBag.PacienteId = new SelectList(
            _context.Pacientes.Where(p => p.Activo).OrderBy(p => p.Apellidos)
                .Select(p => new { p.Id, NombreCompleto = p.Apellidos + ", " + p.Nombres }),
            "Id", "NombreCompleto", cita?.PacienteId);
        ViewBag.OdontologoId = new SelectList(
            _context.Odontologos.Where(o => o.Activo).OrderBy(o => o.Apellidos)
                .Select(o => new { o.Id, NombreCompleto = o.Apellidos + ", " + o.Nombres }),
            "Id", "NombreCompleto", cita?.OdontologoId);
        ViewBag.Estados = new SelectList(
            new List<string> { "Pendiente", "Confirmada", "EnCurso", "Atendida", "Cancelada", "NoAsistio" },
            cita?.Estado);
    }
}
