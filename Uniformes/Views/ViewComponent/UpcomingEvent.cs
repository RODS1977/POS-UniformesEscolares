using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Uniformes.Data;

namespace Uniformes.DetalleVenta
{
    public class DetalleVentaViewComponent : ViewComponent
    {
        private readonly UniformesDbContext _context;

        public DetalleVentaViewComponent(UniformesDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int ventaId)
        {
            var detalles = await _context.DetalleVentas
                                  .Where(d => d.VentaId == ventaId)
                                  .Include(d => d.Producto)
                                  .ToListAsync();
            return View(detalles);
        }
    }

}
