using FAE.Models;
using FAE.Models.ViewModels;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace FAE.Controllers
{
    public class UsuariosController : Controller
    {
        private DbFAEEntities1 db = new DbFAEEntities1();

        // GET: Usuarios/Edit/5
        public ActionResult Edit(int id)
        {
            var usuario = db.Usuarios
                .Include(u => u.Direcciones)
                .Include(u => u.Roles)
                .FirstOrDefault(u => u.IdUsuario == id);

            if (usuario == null)
                return HttpNotFound();
            var vm = new UsuarioFormVM
            {
                IdUsuario = usuario.IdUsuario,
                Identificacion = usuario.Identificacion,
                Nombres = usuario.Nombres,
                FechaNacimiento = usuario.FechaNacimiento,
                Direccion = usuario.Direcciones.Direccion,
                Telefono = usuario.Telefono,
                Email = usuario.Email,
                Estado = usuario.Estado,      // bool → bool ✅
                IdRol = usuario.IdRol         // int → int ✅
            };

            return View(vm);
        }

        // POST: Usuarios/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UsuarioFormVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var usuario = db.Usuarios
                .Include(u => u.Direcciones)
                .FirstOrDefault(u => u.IdUsuario == vm.IdUsuario);

            if (usuario == null)
                return HttpNotFound();

            usuario.Identificacion = vm.Identificacion;
            usuario.Nombres = vm.Nombres;
            usuario.FechaNacimiento = vm.FechaNacimiento;
            usuario.Telefono = vm.Telefono;
            usuario.Email = vm.Email;
            usuario.Estado = vm.Estado;

            // Dirección STRING
            usuario.Direcciones.Direccion = vm.Direccion;

            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
