using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Onichip.Models;

namespace Onichip.Controllers
{
    public class AdminController : Controller
    {
        private OnichipDbContext db = new OnichipDbContext();

        private bool EsAdmin()
        {
            return (Session["Rol"] != null && Session["Rol"].ToString() == "Admin");
        }

        // GET: Admin
        public ActionResult Index()
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Auth");

            return View(db.Usuarios.ToList());
        }

        // GET: Admin/Details/5
        public ActionResult Details(int? id)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Auth");

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Usuario usuario = db.Usuarios.Find(id);
            if (usuario == null)
                return HttpNotFound();

            return View(usuario);
        }

        // GET: Admin/Create
        public ActionResult Create()
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Auth");

            return View();
        }

        // POST: Admin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "UsuarioID,Nombre,Apellido,Email,Password,Telefono,Direccion,Rol")] Usuario usuario)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Auth");

            if (ModelState.IsValid)
            {
                db.Usuarios.Add(usuario);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(usuario);
        }

        // GET: Admin/Edit/5
        public ActionResult Edit(int? id)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Auth");

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Usuario usuario = db.Usuarios.Find(id);
            if (usuario == null)
                return HttpNotFound();

            return View(usuario);
        }

        // POST: Admin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "UsuarioID,Nombre,Apellido,Email,Password,Telefono,Direccion,Rol")] Usuario usuario)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Auth");

            if (ModelState.IsValid)
            {
                db.Entry(usuario).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(usuario);
        }

        // GET: Admin/Delete/5
        public ActionResult Delete(int? id)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Auth");

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Usuario usuario = db.Usuarios.Find(id);
            if (usuario == null)
                return HttpNotFound();

            return View(usuario);
        }

        // POST: Admin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Auth");

            Usuario usuario = db.Usuarios.Find(id);
            db.Usuarios.Remove(usuario);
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
