using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Uniformes.Data;
using Uniformes.Models;

namespace Uniformes.Controllers
{
    public class VentasController : Controller
    {
        private readonly UniformesDbContext _context;

        public VentasController(UniformesDbContext context)
        {
            _context = context;
        }

        // GET: Ventas
        public async Task<IActionResult> Index()
        {
            var uniformesDbContext = _context.Ventas.Include(v => v.Cliente);
            return View(await uniformesDbContext.ToListAsync());
        }

        // En tu VentaController
        [HttpGet]
        public IActionResult ObtenerDetallesVenta(int ventaId)
        {
            var detalles = _context.DetalleVentas
                                .Where(d => d.VentaId == ventaId)
                                .Include(d => d.Producto)
                                .ToList();

            return PartialView("_DetallesVentaPartial", detalles);
        }

        // GET: Ventas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Ventas == null)
            {
                return NotFound();
            }

            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                .FirstOrDefaultAsync(m => m.Id_Vta == id);
            if (venta == null)
            {
                return NotFound();
            }

            ViewData["DetalleVentas"] = venta.Detalles;

            return View(venta);
        }

        // GET: Ventas/Create
        public IActionResult Create()
        {
            ViewData["Cliente_Id"] = new SelectList(_context.Clientes, "Id_Clte", "Email");
            return View();
        }

        // POST: Ventas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id_Vta,Cliente_Id,Fecha,Total")] Venta venta)
        {
            venta.Cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Id_Clte == venta.Cliente_Id);
            if (ModelState.IsValid)
            {
                await _context.AddAsync(venta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Cliente_Id"] = new SelectList(_context.Clientes, "Id_Clte", "Email", venta.Cliente_Id);
            return View(venta);
        }

        // GET: Ventas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Ventas == null)
            {
                return NotFound();
            }

            var venta = await _context.Ventas.FindAsync(id);
            if (venta == null)
            {
                return NotFound();
            }
            ViewData["Cliente_Id"] = new SelectList(_context.Clientes, "Id_Clte", "Email", venta.Cliente_Id);
            return View(venta);
        }

        // POST: Ventas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id_Vta,Cliente_Id,Fecha,Total")] Venta venta)
        {
            if (id != venta.Id_Vta)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(venta);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VentaExists(venta.Id_Vta))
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
            ViewData["Cliente_Id"] = new SelectList(_context.Clientes, "Id_Clte", "Email", venta.Cliente_Id);
            return View(venta);
        }

        // GET: Ventas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Ventas == null)
            {
                return NotFound();
            }

            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .FirstOrDefaultAsync(m => m.Id_Vta == id);
            if (venta == null)
            {
                return NotFound();
            }

            return View(venta);
        }

        // POST: Ventas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Ventas == null)
            {
                return Problem("Entity set 'UniformesDbContext.Ventas'  is null.");
            }
            var venta = await _context.Ventas.FindAsync(id);
            if (venta != null)
            {
                _context.Ventas.Remove(venta);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VentaExists(int id)
        {
          return (_context.Ventas?.Any(e => e.Id_Vta == id)).GetValueOrDefault();
        }
    }
}
