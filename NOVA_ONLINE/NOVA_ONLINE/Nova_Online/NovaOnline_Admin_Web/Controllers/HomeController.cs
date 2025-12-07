using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

public class HomeController : Controller
{
    // ======================================
    // 🔥 INDEX → SOLO PARA ADMIN (ROL 1)
    // ======================================
    public IActionResult Index()
    {
        int tipo = HttpContext.Session.GetInt32("TipoUsuario") ?? 0;

        // Si no es ADMIN → mandarlo a ClientePanel
        if (tipo != 1)
            return RedirectToAction("ClientePanel");

        // 🔥 Ahora el admin siempre va al Dashboard
        return RedirectToAction("Dashboard");
    }

    // ======================================
    // 🔥 DASHBOARD → SOLO PARA ADMIN
    // ======================================
    public IActionResult Dashboard()
    {
        int tipo = HttpContext.Session.GetInt32("TipoUsuario") ?? 0;

        // Bloquear acceso si NO es admin
        if (tipo != 1)
            return RedirectToAction("ClientePanel");

        return View();
    }


    // ======================================
    // 🔥 PANEL DE CLIENTE (ROL 2)
    // ======================================
    public IActionResult ClientePanel()
    {
        int tipo = HttpContext.Session.GetInt32("TipoUsuario") ?? 0;

        // Si NO ES CLIENTE → lo enviamos al Index (admin)
        if (tipo != 2)
            return RedirectToAction("Index");

        string nombre = HttpContext.Session.GetString("NombreUsuario") ?? "Usuario";

        ViewBag.Nombre = nombre;
        ViewBag.Tipo = tipo;

        return View();
    }
}
