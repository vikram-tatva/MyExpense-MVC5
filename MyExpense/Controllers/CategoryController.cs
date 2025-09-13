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
    [Authorize]
    public class CategoryController : Controller
    {
        private MEDBDefaultContext db = new MEDBDefaultContext();

        // GET: categories
        public ActionResult Index()
        {
            var categories = db.categories.Include(c => c.user).Include(c => c.user1);
            return View(categories.ToList());
        }

        // GET: categories/Details/5
        public ActionResult Details(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            category category = db.categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        // GET: categories/Create
        public ActionResult Create()
        {
            ViewBag.categorytypeid = new SelectList(db.categorytypes, "categorytypeid", "categorytypename");
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname");
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname");
            return View();
        }

        // POST: categories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "categoryid,categoryname,categorytypeid,createdby,createddate,lastupdatedby,lastupdateddate")] category category)
        {
            if (ModelState.IsValid)
            {
                category.categoryid = Guid.NewGuid();
                db.categories.Add(category);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.categorytypeid = new SelectList(db.categorytypes, "categorytypeid", "categorytypename", category.categorytypeid);
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname", category.createdby);
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname", category.lastupdatedby);
            return View(category);
        }

        // GET: categories/Edit/5
        public ActionResult Edit(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            category category = db.categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }

            ViewBag.categorytypeid = new SelectList(db.categorytypes, "categorytypeid", "categorytypename", category.categorytypeid);
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname", category.createdby);
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname", category.lastupdatedby);
            return View(category);
        }

        // POST: categories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "categoryid,categoryname,categorytypeid,createdby,createddate,lastupdatedby,lastupdateddate")] category category)
        {
            if (ModelState.IsValid)
            {
                db.Entry(category).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.categorytypeid = new SelectList(db.categorytypes, "categorytypeid", "categorytypename", category.categorytypeid);
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname", category.createdby);
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname", category.lastupdatedby);
            return View(category);
        }

        // GET: categories/Delete/5
        public ActionResult Delete(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            category category = db.categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        // POST: categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            category category = db.categories.Find(id);
            db.categories.Remove(category);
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
