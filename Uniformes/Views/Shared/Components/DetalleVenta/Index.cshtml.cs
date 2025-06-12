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
    public class IndexModel : PageModel
    {
        private readonly Uniformes.Data.UniformesDbContext _context;

        public IndexModel(Uniformes.Data.UniformesDbContext context)
        {
            _context = context;
        }

        public IList<DetalleVenta> DetalleVenta { get;set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.DetalleVentas != null)
            {
                DetalleVenta = await _context.DetalleVentas
                .Include(d => d.Producto)
                .Include(d => d.Venta).ToListAsync();
            }
        }
    }
}
