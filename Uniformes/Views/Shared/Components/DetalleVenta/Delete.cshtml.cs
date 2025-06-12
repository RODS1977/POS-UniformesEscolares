using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Uniformes.Data;
using Uniformes.Models;

namespace Uniformes.Views.Shared.Components.DetalleVenta
{
    public class DeleteModel : PageModel
    {
        private readonly Uniformes.Data.UniformesDbContext _context;

        public DeleteModel(Uniformes.Data.UniformesDbContext context)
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

            var detalleventa = await _context.DetalleVentas.FirstOrDefaultAsync(m => m.Id_dVta == id);

            if (detalleventa == null)
            {
                return NotFound();
            }
            else 
            {
                DetalleVenta = detalleventa;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null || _context.DetalleVentas == null)
            {
                return NotFound();
            }
            var detalleventa = await _context.DetalleVentas.FindAsync(id);

            if (detalleventa != null)
            {
                DetalleVenta = detalleventa;
                _context.DetalleVentas.Remove(DetalleVenta);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
