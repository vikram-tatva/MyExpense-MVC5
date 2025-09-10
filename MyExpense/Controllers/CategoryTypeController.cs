using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MyExpense.Models;

namespace MyExpense.Controllers
{
    public class CategoryTypeController : Controller
    {
        private MEDBDefaultContext db = new MEDBDefaultContext();

        // GET: CategoryType
        public ActionResult Index()
        {
            var categorytypes = db.categorytypes.Include(c => c.user).Include(c => c.user1);
            return View(categorytypes.ToList());
        }

        // GET: CategoryType/Details/5
        public ActionResult Details(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            categorytype categorytype = db.categorytypes.Find(id);
            if (categorytype == null)
            {
                return HttpNotFound();
            }
            return View(categorytype);
        }

        // GET: CategoryType/Create
        public ActionResult Create()
        {
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname");
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname");
            return View();
        }

        // POST: CategoryType/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "categorytypeid,categorytypename,createdby,createddate,lastupdatedby,lastupdateddate")] categorytype categorytype)
        {
            if (ModelState.IsValid)
            {
                categorytype.categorytypeid = Guid.NewGuid();
                db.categorytypes.Add(categorytype);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.createdby = new SelectList(db.users, "userid", "firstname", categorytype.createdby);
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname", categorytype.lastupdatedby);
            return View(categorytype);
        }

        // GET: CategoryType/Edit/5
        public ActionResult Edit(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            categorytype categorytype = db.categorytypes.Find(id);
            if (categorytype == null)
            {
                return HttpNotFound();
            }
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname", categorytype.createdby);
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname", categorytype.lastupdatedby);
            return View(categorytype);
        }

        // POST: CategoryType/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "categorytypeid,categorytypename,createdby,createddate,lastupdatedby,lastupdateddate")] categorytype categorytype)
        {
            if (ModelState.IsValid)
            {
                db.Entry(categorytype).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname", categorytype.createdby);
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname", categorytype.lastupdatedby);
            return View(categorytype);
        }

        // GET: CategoryType/Delete/5
        public ActionResult Delete(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            categorytype categorytype = db.categorytypes.Find(id);
            if (categorytype == null)
            {
                return HttpNotFound();
            }
            return View(categorytype);
        }

        // POST: CategoryType/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            categorytype categorytype = db.categorytypes.Find(id);
            db.categorytypes.Remove(categorytype);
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
