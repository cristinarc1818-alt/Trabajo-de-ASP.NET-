using Microsoft.AspNetCore.Mvc;
using Proyecto_de_c_.Models;

namespace Proyecto_de_c_.Controllers
{
    public class ProductoController : Controller
    {
        
        private static readonly List<Producto> _bd = new()
        {
            new Producto { Id = 1, Nombre = "Teclado Mecánico", Precio = 2500, Stock = 10, CodigoSku = "TEC-0001", Activo = true, Descripcion = "Teclado mecánico switches Cherry MX" },
            new Producto { Id = 2, Nombre = "Monitor 27", Precio = 15000, Stock = 5, CodigoSku = "MON-0002", Activo = true, Descripcion = "Monitor IPS 4K" }
        };

        private static int _nextId = 3;

        
        public IActionResult Index()
        {
            return View(_bd);
        }

      
        public IActionResult Detalle(int id)
        {
            var producto = _bd.FirstOrDefault(p => p.Id == id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Producto modelo)
        {
            if (_bd.Any(p => p.CodigoSku == modelo.CodigoSku))
                ModelState.AddModelError(nameof(modelo.CodigoSku),
                    "Código SKU ya en uso");

            if (!ModelState.IsValid)
                return View(modelo);

            modelo.Id = _nextId++;

            _bd.Add(modelo);

            TempData["Exito"] = $"Producto '{modelo.Nombre}' creado.";

            return RedirectToAction("Index");
        }

       
        public IActionResult Editar(int id)
        {
            var producto = _bd.FirstOrDefault(p => p.Id == id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(int id, Producto modelo)
        {
            if (id != modelo.Id)
                return BadRequest();

            if (_bd.Any(p => p.CodigoSku == modelo.CodigoSku && p.Id != id))
                ModelState.AddModelError(nameof(modelo.CodigoSku),
                    "Código SKU ya usado por otro producto");

            if (!ModelState.IsValid)
                return View(modelo);

            var existente = _bd.First(p => p.Id == id);

            existente.Nombre = modelo.Nombre;
            existente.Descripcion = modelo.Descripcion;
            existente.Precio = modelo.Precio;
            existente.Stock = modelo.Stock;
            existente.CodigoSku = modelo.CodigoSku;
            existente.Activo = modelo.Activo;

            TempData["Exito"] = $"Producto '{modelo.Nombre}' actualizado.";

            return RedirectToAction("Index");
        }

        public IActionResult Eliminar(int id)
        {
            var producto = _bd.FirstOrDefault(p => p.Id == id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarConfirmado(int id)
        {
            var producto = _bd.FirstOrDefault(p => p.Id == id);

            if (producto != null)
            {
                _bd.Remove(producto);

                TempData["Exito"] = $"Producto '{producto.Nombre}' eliminado.";
            }

            return RedirectToAction("Index");
        }
    }
}