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
    public class PublicacionesController : Controller
    {
        private DbFAEEntities1 db = new DbFAEEntities1();

        // GET: Publicaciones
        public ActionResult Index()
        {
            return View(db.Publicaciones.ToList());
        }

        // GET: Publicaciones/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Publicaciones publicaciones = db.Publicaciones.Find(id);
            if (publicaciones == null)
            {
                return HttpNotFound();
            }
            return View(publicaciones);
        }

        // GET: Publicaciones/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Publicaciones/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdPublicacion,Fecha,Titulo,Descripcion,EstadoPublicacion")] Publicaciones publicaciones)
        {
            if (ModelState.IsValid)
            {
                db.Publicaciones.Add(publicaciones);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(publicaciones);
        }

        // GET: Publicaciones/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Publicaciones publicaciones = db.Publicaciones.Find(id);
            if (publicaciones == null)
            {
                return HttpNotFound();
            }
            return View(publicaciones);
        }

        // POST: Publicaciones/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdPublicacion,Fecha,Titulo,Descripcion,EstadoPublicacion")] Publicaciones publicaciones)
        {
            if (ModelState.IsValid)
            {
                db.Entry(publicaciones).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(publicaciones);
        }

        // GET: Publicaciones/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Publicaciones publicaciones = db.Publicaciones.Find(id);
            if (publicaciones == null)
            {
                return HttpNotFound();
            }
            return View(publicaciones);
        }

        // POST: Publicaciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Publicaciones publicaciones = db.Publicaciones.Find(id);
            db.Publicaciones.Remove(publicaciones);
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
