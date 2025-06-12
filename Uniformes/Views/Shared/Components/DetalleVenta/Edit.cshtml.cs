using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Uniformes.Data;
using Uniformes.Models;

namespace Uniformes.Views.Shared.Components.DetalleVenta
{
    public class EditModel : PageModel
    {
        private readonly Uniformes.Data.UniformesDbContext _context;

        public EditModel(Uniformes.Data.UniformesDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public DetalleVenta DetalleVenta { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null || _context.DetalleVentas == null)
            {
                return NotFound();
            }

            var detalleventa =  await _context.DetalleVentas.FirstOrDefaultAsync(m => m.Id_dVta == id);
            if (detalleventa == null)
            {
                return NotFound();
            }
            DetalleVenta = detalleventa;
           ViewData["ProductoId"] = new SelectList(_context.Productos, "Id_Prod", "CodigoBarras");
           ViewData["VentaId"] = new SelectList(_context.Ventas, "Id_Vta", "Id_Vta");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(DetalleVenta).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DetalleVentaExists(DetalleVenta.Id_dVta))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool DetalleVentaExists(int id)
        {
          return (_context.DetalleVentas?.Any(e => e.Id_dVta == id)).GetValueOrDefault();
        }
    }
}
