using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NDD.Data;
using NDD.Models;

namespace NDD.Controllers
{
    public class EntidadesController : Controller
    {
        private readonly AppDbContext _context;

        public EntidadesController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var empresas = await _context.Empresas.ToListAsync();
            var terceiroSetor = await _context.TerceirosSetor.ToListAsync();

            var entidades =
            (
                Empresas: empresas.AsEnumerable(),
                TerceirosSetor: terceiroSetor.AsEnumerable()
            );
            return View(entidades);
        }

        public ActionResult CriarEmpresa() => View();

        [HttpPost]
        public async Task<IActionResult> CriarEmpresa(Empresa empresa)
        {
            if (ModelState.IsValid)
            {
                _context.Add(empresa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(empresa);
        }

        public async Task<IActionResult> EditarEmpresa(int id)
        {
            var empresa = await _context.Empresas.FindAsync(id);
            if (empresa == null) return NotFound();
            return View(empresa);
        }

        [HttpPost]
        public async Task<IActionResult> EditarEmpresa(int id, Empresa empresa)
        {
            if (id != empresa.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(empresa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(empresa);
        }

        public ActionResult CriarTerceiroSetor() => View();

        [HttpPost]
        public async Task<IActionResult> CriarTerceiroSetor(TerceiroSetor terceiroSetor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(terceiroSetor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(terceiroSetor);
        }

        public async Task<IActionResult> EditarTerceiroSetor(int id)
        {
            var terceiroSetor = await _context.TerceirosSetor.FindAsync(id);
            if (terceiroSetor == null) return NotFound();
            return View(terceiroSetor);
        }

        [HttpPost]
        public async Task<IActionResult> EditarTerceiroSetor(int id, TerceiroSetor terceiroSetor)
        {
            if (id != terceiroSetor.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(terceiroSetor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(terceiroSetor);
        }

        public async Task<IActionResult> DeletarEntidade(int id)
        {
            var entidade = await _context.Set<Entidade>().FindAsync(id);
            if (entidade == null) return NotFound();
            return View(entidade);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmarExclusao(int id)
        {
            var entidade = await _context.Set<Entidade>().FindAsync(id);
            if (entidade != null)
            {
                _context.Remove(entidade);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}