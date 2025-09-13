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
    public class TransactionController : Controller
    {
        private MEDBDefaultContext db = new MEDBDefaultContext();

        // GET: Transaction
        public ActionResult Index()
        {
            var transactions = db.transactions.Include(t => t.user).Include(t => t.user1);
            return View(transactions.ToList());
        }

        // GET: Transaction/Details/5
        public ActionResult Details(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            transaction transaction = db.transactions.Find(id);
            if (transaction == null)
            {
                return HttpNotFound();
            }
            return View(transaction);
        }

        // GET: Transaction/Create
        public ActionResult Create()
        {
            ViewBag.categoryid = new SelectList(db.categories, "categoryid", "categoryname");
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname");
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname");
            return View();
        }

        // POST: Transaction/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "transactionid,description,amount,categoryid,createdby,createddate,lastupdatedby,lastupdateddate")] transaction transaction)
        {
            if (ModelState.IsValid)
            {
                transaction.transactionid = Guid.NewGuid();
                db.transactions.Add(transaction);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.categoryid = new SelectList(db.categories, "categoryid", "categoryname", transaction.categoryid);
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname", transaction.createdby);
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname", transaction.lastupdatedby);
            return View(transaction);
        }

        // GET: Transaction/Edit/5
        public ActionResult Edit(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            transaction transaction = db.transactions.Find(id);
            if (transaction == null)
            {
                return HttpNotFound();
            }

            ViewBag.categoryid = new SelectList(db.categories, "categoryid", "categoryname", transaction.categoryid);
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname", transaction.createdby);
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname", transaction.lastupdatedby);
            return View(transaction);
        }

        // POST: Transaction/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "transactionid,description,amount,categoryid,createdby,createddate,lastupdatedby,lastupdateddate")] transaction transaction)
        {
            if (ModelState.IsValid)
            {
                db.Entry(transaction).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.categoryid = new SelectList(db.categories, "categoryid", "categoryname", transaction.categoryid);
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname", transaction.createdby);
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname", transaction.lastupdatedby);
            return View(transaction);
        }

        // GET: Transaction/Delete/5
        public ActionResult Delete(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            transaction transaction = db.transactions.Find(id);
            if (transaction == null)
            {
                return HttpNotFound();
            }
            return View(transaction);
        }

        // POST: Transaction/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            transaction transaction = db.transactions.Find(id);
            db.transactions.Remove(transaction);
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
