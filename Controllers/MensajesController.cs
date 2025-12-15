using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using FAE.Models;

namespace FAE.Controllers
{
    public class MensajesController : Controller
    {
        private DbFAEEntities1 db = new DbFAEEntities1();

        // GET: Mensajes
        public ActionResult Index()
        {
            var mensajes = db.Mensajes.Include(m => m.Usuarios);
            return View(mensajes.ToList());
        }

        // GET: Mensajes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Mensajes mensajes = db.Mensajes.Find(id);
            if (mensajes == null)
            {
                return HttpNotFound();
            }
            return View(mensajes);
        }

        // GET: Mensajes/Create
        public ActionResult Create()
        {
            ViewBag.IdUsuario = new SelectList(db.Usuarios, "IdUsuario", "Nombres");
            return View();
        }

        // POST: Mensajes/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdMensaje,IdUsuario,IdPublicacion,Texto,Fecha")] Mensajes mensajes)
        {
            if (ModelState.IsValid)
            {
                db.Mensajes.Add(mensajes);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.IdUsuario = new SelectList(db.Usuarios, "IdUsuario", "Nombres", mensajes.IdUsuario);
            return View(mensajes);
        }

        // GET: Mensajes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Mensajes mensajes = db.Mensajes.Find(id);
            if (mensajes == null)
            {
                return HttpNotFound();
            }
            ViewBag.IdUsuario = new SelectList(db.Usuarios, "IdUsuario", "Nombres", mensajes.IdUsuario);
            return View(mensajes);
        }

        // POST: Mensajes/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdMensaje,IdUsuario,IdPublicacion,Texto,Fecha")] Mensajes mensajes)
        {
            if (ModelState.IsValid)
            {
                db.Entry(mensajes).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.IdUsuario = new SelectList(db.Usuarios, "IdUsuario", "Nombres", mensajes.IdUsuario);
            return View(mensajes);
        }

        // GET: Mensajes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Mensajes mensajes = db.Mensajes.Find(id);
            if (mensajes == null)
            {
                return HttpNotFound();
            }
            return View(mensajes);
        }

        // POST: Mensajes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Mensajes mensajes = db.Mensajes.Find(id);
            db.Mensajes.Remove(mensajes);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
