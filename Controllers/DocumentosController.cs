using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NDD.Data;
using NDD.Models;

namespace NDD.Controllers
{
    public class DocumentosController : Controller
    {
        private readonly AppDbContext _context;

        public DocumentosController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var temporarios = await _context.DocumentosTemporarios.ToListAsync();
            var definitivo = await _context.DocumentosDefinitivos.ToListAsync();

            var documentos =
            (
                Temporarios: temporarios.AsEnumerable(),
                Definitivos: definitivo.AsEnumerable()
            );
            return View(documentos);
        }

        public ActionResult CriarDocumentoDef() => View();

        [HttpPost]
        public async Task<IActionResult> CriarDocumentoDef(DocumentoDefinitivo documento)
        {
            if (ModelState.IsValid)
            {
                _context.Add(documento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(documento);
        }

        public async Task<IActionResult> EditarDocumentoDef(int id)
        {
            var documento = await _context.DocumentosDefinitivos.FindAsync(id);
            if (documento == null) return NotFound();
            return View(documento);
        }

        [HttpPost]
        public async Task<IActionResult> EditarDocumentoDef(int id, DocumentoDefinitivo documento)
        {
            if (id != documento.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(documento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(documento);
        }

        public ActionResult CriarDocumentoTemp() => View();

        [HttpPost]
        public async Task<IActionResult> CriarDocumentoTemp(DocumentoTemporario documentoTemporario)
        {
            if (ModelState.IsValid)
            {
                _context.Add(documentoTemporario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(documentoTemporario);
        }
        public async Task<IActionResult> EditarDocumentoTemp(int id)
        {
            var documentoTemporario = await _context.DocumentosTemporarios.FindAsync(id);
            if (documentoTemporario == null) return NotFound();
            return View(documentoTemporario);
        }
        [HttpPost]
        public async Task<IActionResult> EditarDocumentoTemp(int id, DocumentoTemporario documentoTemporario)
        {
            if (id != documentoTemporario.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(documentoTemporario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(documentoTemporario);
        }

        public async Task<IActionResult> DeletarDocumento(int id)
        {
            var documento = await _context.Set<Documento>().FindAsync(id);
            if (documento == null) return NotFound();
            return View(documento);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmarExclusao(int id)
        {
            var documento = await _context.Set<Documento>().FindAsync(id);
            if (documento != null)
            {
                _context.Remove(documento);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}