using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MyExpense.Helper.Password;
using MyExpense.Models;

namespace MyExpense.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private MEDBDefaultContext db = new MEDBDefaultContext();

        // GET: User
        public ActionResult Index()
        {
            var users = db.users.Include(u => u.role).Include(u => u.user1).Include(u => u.user2);
            return View(users.ToList());
        }

        // GET: User/Details/5
        public ActionResult Details(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            user user = db.users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
        }

        // GET: User/Create
        public ActionResult Create()
        {
            ViewBag.roleid = new SelectList(db.roles, "roleid", "rolename");
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname");
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname");
            return View();
        }

        // POST: User/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "userid,firstname,lastname,roleid,username,email,contactno,password,isactive,islocked,createdby,createddate,lastupdatedby,lastupdateddate")] user user)
        {
            if (ModelState.IsValid)
            {
                user.userid = Guid.NewGuid();
                user.password = PasswordHelper.HashPassword(user.password);
                user.isactive = true;
                user.islocked = false;
                db.users.Add(user);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.roleid = new SelectList(db.roles, "roleid", "rolename", user.roleid);
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname", user.createdby);
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname", user.lastupdatedby);
            return View(user);
        }

        // GET: User/Edit/5
        public ActionResult Edit(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            user user = db.users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            ViewBag.roleid = new SelectList(db.roles, "roleid", "rolename", user.roleid);
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname", user.createdby);
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname", user.lastupdatedby);
            return View(user);
        }

        // POST: User/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "userid,firstname,lastname,roleid,username,email,contactno,isactive,islocked")] user user)
        {
            if (ModelState.IsValid)
            {
                db.Entry(user).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.roleid = new SelectList(db.roles, "roleid", "rolename", user.roleid);
            ViewBag.createdby = new SelectList(db.users, "userid", "firstname", user.createdby);
            ViewBag.lastupdatedby = new SelectList(db.users, "userid", "firstname", user.lastupdatedby);
            return View(user);
        }

        // GET: User/Delete/5
        public ActionResult Delete(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            user user = db.users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
        }

        // POST: User/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            user user = db.users.Find(id);
            db.users.Remove(user);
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
