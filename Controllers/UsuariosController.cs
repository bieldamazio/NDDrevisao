using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NDD.Data;
using NDD.Models;

namespace NDD.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var clientes = await _context.Clientes.ToListAsync();
            var gestores = await _context.Gestores.ToListAsync();

            var usuarios =
            (
                Clientes: clientes.AsEnumerable(),
                Gestores: gestores.AsEnumerable()
            );
            return View(usuarios);
        }

        public ActionResult CriarCliente() => View();

        [HttpPost]
        public async Task<IActionResult> CriarCliente(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cliente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }
        public async Task<IActionResult> EditarCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();
            return View(cliente);
        }
        [HttpPost]
        public async Task<IActionResult> EditarCliente(int id, Cliente cliente)
        {
            if (id != cliente.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(cliente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }

        public ActionResult CriarGestor() => View();

        [HttpPost]
        public async Task<IActionResult> CriarGestor(Gestor gestor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(gestor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(gestor);
        }
        public async Task<IActionResult> EditarGestor(int id)
        {
            var gestor = await _context.Gestores.FindAsync(id);
            if (gestor == null) return NotFound();
            return View(gestor);
        }
        [HttpPost]
        public async Task<IActionResult> EditarGestor(int id, Gestor gestor)
        {
            if (id != gestor.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(gestor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(gestor);
        }

        public async Task<IActionResult> DeletarUsuario(int id)
        {
            var usuario = await _context.Set<Usuario>().FindAsync(id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmarExclusao(int id)
        {
            var usuario = await _context.Set<Usuario>().FindAsync(id);
            if (usuario != null)
            {
                _context.Remove(usuario);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}