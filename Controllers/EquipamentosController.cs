using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TesteSite.Models;
 
namespace TesteSite.Controllers
{
    public class EquipamentosController : Controller
    {
        private readonly ApplicationDbContext _context;
        public EquipamentosController(ApplicationDbContext context)
        {
            _context = context;
        } 
        // Listar todos os equipamentos (Mapeia para /Equipamentos)
        public async Task<IActionResult> Index()
        {
            var equipamentos = await _context.Equipamentos.ToListAsync();

            return View(equipamentos);
        }
        // Página para criar um novo equipamento (GET: /Equipamentos/Create)
        public IActionResult Create()
        {
            return View();
        }
        // Guardar o equipamento enviado pelo formulário (POST: /Equipamentos/Create)

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nome,NumeroSerie")] Equipamento equipamento)
        {
            if (ModelState.IsValid)
            {
                _context.Add(equipamento);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            return View(equipamento);
        }
    }
}
 