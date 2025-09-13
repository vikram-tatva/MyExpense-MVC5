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
    public class AccountController : Controller
    {
        private MEDBDefaultContext db = new MEDBDefaultContext();

        // GET: Account
        public ActionResult Index()
        {
            var accounts = db.accounts.Include(a => a.user).Include(a => a.user1);
            return View(accounts.ToList());
        }

        // GET: Account/Details/5
        public ActionResult Details(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            account account = db.accounts.Find(id);
            if (account == null)
            {
                return HttpNotFound();
            }
            return View(account);
        }

        // GET: Account/Create
        public ActionResult Create()
        {
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname");
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname");
            return View();
        }

        // POST: Account/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "accountid,accountname,balance,accountnumber,bankname,isactive,createdby,createddate,lastupdatedby,lastupdateddate")] account account)
        {
            if (ModelState.IsValid)
            {
                account.accountid = Guid.NewGuid();
                db.accounts.Add(account);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.createdby = new SelectList(db.users, "userid", "firstname", account.createdby);
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname", account.lastupdatedby);
            return View(account);
        }

        // GET: Account/Edit/5
        public ActionResult Edit(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            account account = db.accounts.Find(id);
            if (account == null)
            {
                return HttpNotFound();
            }
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname", account.createdby);
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname", account.lastupdatedby);
            return View(account);
        }

        // POST: Account/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "accountid,accountname,balance,accountnumber,bankname,isactive,createdby,createddate,lastupdatedby,lastupdateddate")] account account)
        {
            if (ModelState.IsValid)
            {
                db.Entry(account).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname", account.createdby);
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname", account.lastupdatedby);
            return View(account);
        }

        // GET: Account/Delete/5
        public ActionResult Delete(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            account account = db.accounts.Find(id);
            if (account == null)
            {
                return HttpNotFound();
            }
            return View(account);
        }

        // POST: Account/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            account account = db.accounts.Find(id);
            db.accounts.Remove(account);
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
