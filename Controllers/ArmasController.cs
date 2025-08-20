using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PD3Object.Models;

namespace PD3Object.Controllers
{
    public class ArmasController : Controller
    {
        private readonly Pd3objectsContext _context;

        public ArmasController(Pd3objectsContext context)
        {
            _context = context;
        }

        // GET: Armas
        public async Task<IActionResult> Index()
        {
            //Visualizar todas las armas con sus datos foraneos
            var armas = _context.Armas
                .Include(a => a.IdInvSlotNavigation)
                .Include(a => a.IdTipoArmaNavigation)
                .Include(a => a.IdTipoDisparoNavigation)
                .OrderBy(a => a.IdArma);

            return View(await armas.ToListAsync());
        }

        // GET: Armas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //Visualizar todas las armas con sus datos foraneos
            var armas = await _context.Armas
                .Include(a => a.IdInvSlotNavigation)
                .Include(a => a.IdTipoArmaNavigation)
                .Include(a => a.IdTipoDisparoNavigation)
                .FirstOrDefaultAsync(m => m.IdArma == id);

            if (armas == null)
            {
                return NotFound();
            }

            //Listado de selección de datos foraneos
            //┏━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┓
            var tipoArmasSelec = _context.TipoArmas
                .Select(ta => new { idtipoArmas = ta.IdTipoArma, tipoArmastext = ta.NombreTipoArma })
                .ToList();

            ViewBag.TipoArmasSelec = tipoArmasSelec;

            var tipoDisparosSelec = _context.TipoDisparos
                .Select(td => new { idtipoDisparos = td.IdTipoDisparo, tipoDisparostext = td.NombreTipoDisparo })
                .ToList();

            ViewBag.TipoDisparosSelec = tipoDisparosSelec;

            var slotInventariosSelec = _context.SlotInventarios
                .Select(si => new { idslotInventarios = si.IdInvSlot, slotInventariostext = si.InvSlotName })
                .ToList();

            ViewBag.SlotInventariosSelec = slotInventariosSelec;
            //┗━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┛

            return View(armas);
        }

        // GET: Armas/Create
        public IActionResult Create()
        {
            //Listado de selección de datos foraneos
            //┏━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┓
            var tipoArmasSelec = _context.TipoArmas
                .Select(ta => new { idtipoArmas = ta.IdTipoArma, tipoArmastext = ta.NombreTipoArma })
                .ToList();

            ViewBag.TipoArmasSelec = tipoArmasSelec;

            var tipoDisparosSelec = _context.TipoDisparos
                .Select(td => new { idtipoDisparos = td.IdTipoDisparo, tipoDisparostext = td.NombreTipoDisparo })
                .ToList();

            ViewBag.TipoDisparosSelec = tipoDisparosSelec;

            var slotInventariosSelec = _context.SlotInventarios
                .Select(si => new { idslotInventarios = si.IdInvSlot, slotInventariostext = si.InvSlotName })
                .ToList();

            ViewBag.SlotInventariosSelec = slotInventariosSelec;
            //┗━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┛

            return View();
        }

        // POST: Armas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(float addPrecio, int addIdTipoArma, string? addNombreArma, double addDamageMax, double addDamageMin,
            int addDisparoRatio, int addRecamara, int addMaxAmmo, int addIdTipoDisparo, int addIdInvSlot, string addAvailability, DateTime addFechaAdded,
            int addMaxLevel)
        {
            //Nueva instancia de Arma
            var arma = new Arma
            {
                Precio = addPrecio,
                IdTipoArma = addIdTipoArma,
                NombreArma = addNombreArma,
                DamageMax = addDamageMax,
                DamageMin = addDamageMin,
                DisparoRatio = addDisparoRatio,
                Recamara = addRecamara,
                MaxAmmo = addMaxAmmo,
                IdTipoDisparo = addIdTipoDisparo,
                IdInvSlot = addIdInvSlot,
                Availability = addAvailability,
                FechaAdded = DateOnly.FromDateTime(addFechaAdded),
                MaxLevel = addMaxLevel
            };

            //Asigna el ID dependiendo de los IDs existentes
            int newIdArma = await CheckingIDs(_context);
            arma.IdArma = newIdArma;

            //Añade el arma a la base de datos con los datos proporcionados
            _context.Armas.Add(arma);
            await _context.SaveChangesAsync();

            //Listado de selección de datos foraneos
            //┏━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┓
            var tipoArmasSelec = _context.TipoArmas
                .Select(ta => new { idtipoArmas = ta.IdTipoArma, tipoArmastext = ta.NombreTipoArma })
                .ToList();

            ViewBag.TipoArmasSelec = tipoArmasSelec;

            var tipoDisparosSelec = _context.TipoDisparos
                .Select(td => new { idtipoDisparos = td.IdTipoDisparo, tipoDisparostext = td.NombreTipoDisparo })
                .ToList();

            ViewBag.TipoDisparosSelec = tipoDisparosSelec;

            var slotInventariosSelec = _context.SlotInventarios
                .Select(si => new { idslotInventarios = si.IdInvSlot, slotInventariostext = si.InvSlotName })
                .ToList();

            ViewBag.SlotInventariosSelec = slotInventariosSelec;
            //┗━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┛

            return RedirectToAction(nameof(Index));
        }

        //Función para asginar ID dependiendo de los IDs existentes
        private async Task<int> CheckingIDs(Pd3objectsContext context)
        {
            //Todos los IDs de las armas ordenados
            var ListaIDs = await context.Armas
                .OrderBy(a => a.IdArma)
                .Select(a => a.IdArma)
                .ToListAsync();

            //Si la lista de IDs está vacía, devolver 1
            if (!ListaIDs.Any())
            {
                return 1;
            }

            //Comprobar huecos en la lista de IDs
            for (int i = 1; i <= ListaIDs.Count + 1; i++)
            {
                //Si el ID no está en la lista, devolverlo
                if (!ListaIDs.Contains(i))
                {
                    return i;
                }
            }

            return ListaIDs.Count + 1; // Si no hay huecos, devolver el siguiente ID

        }

        // GET: Armas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var arma = await _context.Armas.FindAsync(id);
            if (arma == null)
            {
                return NotFound();
            }
            ViewData["IdInvSlot"] = new SelectList(_context.SlotInventarios, "IdInvSlot", "IdInvSlot", arma.IdInvSlot);
            ViewData["IdTipoArma"] = new SelectList(_context.TipoArmas, "IdTipoArma", "IdTipoArma", arma.IdTipoArma);
            ViewData["IdTipoDisparo"] = new SelectList(_context.TipoDisparos, "IdTipoDisparo", "IdTipoDisparo", arma.IdTipoDisparo);
            return View(arma);
        }

        // POST: Armas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdArma,Precio,IdTipoArma,NombreArma,DamageMax,DamageMin,DisparoRatio,Recamara,MaxAmmo,IdTipoDisparo,IdInvSlot,Availability,FechaAdded,MaxLevel")] Arma arma)
        {
            if (id != arma.IdArma)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(arma);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ArmaExists(arma.IdArma))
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
            ViewData["IdInvSlot"] = new SelectList(_context.SlotInventarios, "IdInvSlot", "IdInvSlot", arma.IdInvSlot);
            ViewData["IdTipoArma"] = new SelectList(_context.TipoArmas, "IdTipoArma", "IdTipoArma", arma.IdTipoArma);
            ViewData["IdTipoDisparo"] = new SelectList(_context.TipoDisparos, "IdTipoDisparo", "IdTipoDisparo", arma.IdTipoDisparo);
            return View(arma);
        }

        // GET: Armas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var arma = await _context.Armas
                .Include(a => a.IdInvSlotNavigation)
                .Include(a => a.IdTipoArmaNavigation)
                .Include(a => a.IdTipoDisparoNavigation)
                .FirstOrDefaultAsync(m => m.IdArma == id);
            if (arma == null)
            {
                return NotFound();
            }

            return View(arma);
        }

        // POST: Armas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var arma = await _context.Armas.FindAsync(id);
            if (arma != null)
            {
                _context.Armas.Remove(arma);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ArmaExists(int id)
        {
            return _context.Armas.Any(e => e.IdArma == id);
        }
    }
}
