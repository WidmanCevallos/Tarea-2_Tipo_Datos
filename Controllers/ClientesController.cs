using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tipo_Datos.Data;
using Tipo_Datos.Models.Entidades;

namespace Tipo_Datos.Controllers
{
    public class ClientesController : Controller
    {
        private readonly DatosDbContext _dbContext;
        public ClientesController(DatosDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // LISTAR
        public async Task<IActionResult> Index()
        {
            return View(await _dbContext.Clientes.ToListAsync());
        }


        // DETALLES - GET
        public async Task<IActionResult> Detalle(int? id)
        {
            if (id == null)
                return NotFound();

            var cliente = await _dbContext.Clientes.FindAsync(id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }


        // CREAR NUEVO - GET
        public IActionResult Nuevo()
        {
            return View();
        }

        // CREAR NUEVO - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Nuevo([Bind("Nombres,Email,Telefono,Direccion,Cedula_RUC,Create_At,Update_At,isDelete")] ClientesModel cliente)
        {
            if (ModelState.IsValid)
            {
                _dbContext.Add(cliente);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }

        // ACTUALIZAR - GET
        public async Task<IActionResult> Actualizar(int? id)
        {
            if (id == null)
                return NotFound();

            var cliente = await _dbContext.Clientes.FindAsync(id);
            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        // METODO ACTUALIZAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(int id, [Bind("Id,Nombres,Email,Telefono,Direccion,Cedula_RUC,Create_At,Update_At,isDelete")] ClientesModel cliente)
        {
            if (id != cliente.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _dbContext.Update(cliente);
                    await _dbContext.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExiste(cliente.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }

        // METODO ELIMINAR - GET
        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
                return NotFound();

            var cliente = await _dbContext.Clientes.FirstOrDefaultAsync(c => c.Id == id);
            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        // ELIMINAR - POST
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var cliente = await _dbContext.Clientes.FindAsync(id);
            if (cliente != null)
            {
                _dbContext.Clientes.Remove(cliente);
                await _dbContext.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ClienteExiste(int id)
        {
            return _dbContext.Clientes.Any(e => e.Id == id);
        }
    }
}


