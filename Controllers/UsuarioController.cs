using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmileTech.Models;
using SmileTech.Repository;

public class UsuarioController : Controller
{
    private readonly UsuarioRepository _usuarioRepo;

    public UsuarioController(UsuarioRepository usuarioRepo)
    {
        _usuarioRepo = usuarioRepo;
    }

    public async Task<IActionResult> Index()
    {
        if (HttpContext.Session.GetString("Rol") != "Admin")
            return RedirectToAction("Index", "Login");

        var lista = await _usuarioRepo.ObtenerUsuariosSP();
        return View(lista);
    }

    // ==========================================
    // DETALLES DEL USUARIO (Details)
    // ==========================================
    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        if (HttpContext.Session.GetString("Rol") != "Admin")
            return RedirectToAction("Index", "Login");

        if (id == null) return NotFound();

        var lista = await _usuarioRepo.ObtenerUsuariosSP();
        var usuario = lista.FirstOrDefault(u => u.Id == id);

        if (usuario == null) return NotFound();

        return View(usuario);
    }

    // ==========================================
    // CREAR USUARIO (Create)
    // ==========================================
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        if (HttpContext.Session.GetString("Rol") != "Admin")
            return RedirectToAction("Index", "Login");

        var roles = await _usuarioRepo.ObtenerRolesActivosAsync();
        ViewBag.Roles = new SelectList(roles, "Id", "Nombre");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Usuario usuario, int rolId)
    {
        ModelState.Remove("UsuarioRoles");
        ModelState.Remove("Telefono");

        var existentes = await _usuarioRepo.ObtenerUsuariosSP();
        if (existentes.Any(u => u.NombreUsuario == usuario.NombreUsuario))
        {
            ModelState.AddModelError("NombreUsuario", "Este usuario ya existe.");
        }

        if (ModelState.IsValid)
        {
            await _usuarioRepo.CrearUsuarioSP(usuario, rolId);
            TempData["MensajeExito"] = "Usuario registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        var roles = await _usuarioRepo.ObtenerRolesActivosAsync();
        ViewBag.Roles = new SelectList(roles, "Id", "Nombre", rolId);
        return View(usuario);
    }

    // ==========================================
    // EDITAR USUARIO (Edit)
    // ==========================================
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (HttpContext.Session.GetString("Rol") != "Admin")
            return RedirectToAction("Index", "Login");

        if (id == null) return NotFound();

        var lista = await _usuarioRepo.ObtenerUsuariosSP();
        var usuario = lista.FirstOrDefault(u => u.Id == id);
        if (usuario == null) return NotFound();

        int rolActualId = usuario.UsuarioRoles.FirstOrDefault()?.RolId ?? 0;
        var roles = await _usuarioRepo.ObtenerRolesActivosAsync();
        ViewBag.Roles = new SelectList(roles, "Id", "Nombre", rolActualId);

        return View(usuario);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Usuario usuario, int rolId)
    {
        if (id != usuario.Id) return NotFound();

        ModelState.Remove("UsuarioRoles");
        ModelState.Remove("Telefono");

        if (ModelState.IsValid)
        {
            await _usuarioRepo.EditarUsuarioSP(usuario, rolId);
            TempData["MensajeExito"] = "Los datos del usuario se actualizaron correctamente.";
            return RedirectToAction(nameof(Index));
        }

        var roles = await _usuarioRepo.ObtenerRolesActivosAsync();
        ViewBag.Roles = new SelectList(roles, "Id", "Nombre", rolId);
        return View(usuario);
    }

    // ==========================================
    // ELIMINAR USUARIO (Delete)
    // ==========================================
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (HttpContext.Session.GetString("Rol") != "Admin")
            return RedirectToAction("Index", "Login");

        if (id == null) return NotFound();

        var lista = await _usuarioRepo.ObtenerUsuariosSP();
        var usuario = lista.FirstOrDefault(u => u.Id == id);
        if (usuario == null) return NotFound();

        return View(usuario);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _usuarioRepo.EliminarUsuarioSP(id);
        TempData["MensajeExito"] = "El usuario fue eliminado del sistema.";
        return RedirectToAction(nameof(Index));
    }
}
