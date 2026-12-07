using AD02Mantenimientos.Models;
using AD02Mantenimientos.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AD02Mantenimientos.Controllers;

public class MantenimientosController : Controller
{
    private readonly MantenimientoService _servicio;
    public MantenimientosController(MantenimientoService servicio) => _servicio = servicio;

    public async Task<IActionResult> Index()
    {
        ViewBag.Mensaje = TempData["Mensaje"];
        return View(await _servicio.ObtenerTodos());
    }

    public async Task<IActionResult> Crear()
    {
        await CargarCatalogos();
        return View("Formulario", new Mantenimiento());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Mantenimiento mantenimiento)
    {
        var error = await _servicio.Validar(mantenimiento);
        if (error != null) ModelState.AddModelError("", error);
        if (!ModelState.IsValid)
        {
            await CargarCatalogos();
            return View("Formulario", mantenimiento);
        }
        await _servicio.Crear(mantenimiento);
        TempData["Mensaje"] = "Mantenimiento registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var mantenimiento = await _servicio.ObtenerPorId(id);
        if (mantenimiento == null) return NotFound();
        await CargarCatalogos();
        return View("Formulario", mantenimiento);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, Mantenimiento mantenimiento)
    {
        if (id != mantenimiento.Id) return BadRequest();
        var error = await _servicio.Validar(mantenimiento);
        if (error != null) ModelState.AddModelError("", error);
        if (!ModelState.IsValid)
        {
            await CargarCatalogos();
            return View("Formulario", mantenimiento);
        }
        await _servicio.Actualizar(mantenimiento);
        TempData["Mensaje"] = "Cambios guardados correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id)
    {
        if (await _servicio.ObtenerPorId(id) == null) return NotFound();
        await _servicio.Eliminar(id);
        TempData["Mensaje"] = "Mantenimiento eliminado.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCatalogos()
    {
        ViewBag.Vehiculos = new SelectList(await _servicio.ObtenerVehiculos(), "Id", "Nombre");
        ViewBag.Tipos = new SelectList(await _servicio.ObtenerTipos(), "Id", "Nombre");
    }
}
