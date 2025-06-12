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
    public class DetailsModel : PageModel
    {
        private readonly Uniformes.Data.UniformesDbContext _context;

        public DetailsModel(Uniformes.Data.UniformesDbContext context)
        {
            _context = context;
        }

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
    }
}
