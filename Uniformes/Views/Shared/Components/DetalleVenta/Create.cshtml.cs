using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Uniformes.Data;
using Uniformes.Models;

namespace Uniformes.Views.Shared.Components.DetalleVenta
{
    public class CreateModel : PageModel
    {
        private readonly Uniformes.Data.UniformesDbContext _context;

        public CreateModel(Uniformes.Data.UniformesDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["ProductoId"] = new SelectList(_context.Productos, "Id_Prod", "CodigoBarras");
        ViewData["VentaId"] = new SelectList(_context.Ventas, "Id_Vta", "Id_Vta");
            return Page();
        }

        [BindProperty]
        public DetalleVenta DetalleVenta { get; set; } = default!;
        

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
          if (!ModelState.IsValid || _context.DetalleVentas == null || DetalleVenta == null)
            {
                return Page();
            }

            _context.DetalleVentas.Add(DetalleVenta);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
