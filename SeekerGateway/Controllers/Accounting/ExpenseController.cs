using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.IO;
using SeekerGateway.Models;

namespace SeekerGateway.Controllers
{
    public class ExpenseController : BaseController
    {
        // GET: /Expense/
        public ActionResult Index()
        {
            return View();
        }

        // GET Expense/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.Expenses.ToArray();

            var result = from c in tak
                         select new string[] { c.Id.ToString(), Convert.ToString(c.Id),
            Convert.ToString(c.LedgerHead_ExpenseHeadId.Head),
            Convert.ToString(c.PaymentMethod_PaymentMethodId.Name),
            Convert.ToString(c.Amount),
            Convert.ToString(c.Dated),
            Convert.ToString(c.RunningYearId),
            Convert.ToString(c.Note),
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /Expense/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Expense ObjExpense = db.Expenses.Find(id);
            if (ObjExpense == null)
            {
                return HttpNotFound();
            }
            return View(ObjExpense);
        }
        // GET: /Expense/Create
        public ActionResult Create()
        {
            ViewBag.ExpenseHeadId = new SelectList(db.LedgerHeads, "Id", "Head");
            ViewBag.PaymentMethodId = new SelectList(db.PaymentMethods, "Id", "Name");

            return View();
        }

        // POST: /Expense/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(Expense ObjExpense)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (ModelState.IsValid)
                {


                    db.Expenses.Add(ObjExpense);
                    db.SaveChanges();

                    sb.Append("Sumitted");
                    return Content(sb.ToString());
                }
                else
                {
                    foreach (var key in this.ViewData.ModelState.Keys)
                    {
                        foreach (var err in this.ViewData.ModelState[key].Errors)
                        {
                            sb.Append(err.ErrorMessage + "<br/>");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                sb.Append("Error :" + ex.Message);
            }

            return Content(sb.ToString());

        }
        // GET: /Expense/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Expense ObjExpense = db.Expenses.Find(id);
            if (ObjExpense == null)
            {
                return HttpNotFound();
            }
            ViewBag.ExpenseHeadId = new SelectList(db.LedgerHeads, "Id", "Head", ObjExpense.ExpenseHeadId);
            ViewBag.PaymentMethodId = new SelectList(db.PaymentMethods, "Id", "Name", ObjExpense.PaymentMethodId);

            return View(ObjExpense);
        }

        // POST: /Expense/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(Expense ObjExpense)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (ModelState.IsValid)
                {


                    db.Entry(ObjExpense).State = EntityState.Modified;
                    db.SaveChanges();

                    sb.Append("Sumitted");
                    return Content(sb.ToString());
                }
                else
                {
                    foreach (var key in this.ViewData.ModelState.Keys)
                    {
                        foreach (var err in this.ViewData.ModelState[key].Errors)
                        {
                            sb.Append(err.ErrorMessage + "<br/>");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                sb.Append("Error :" + ex.Message);
            }


            return Content(sb.ToString());

        }
        // GET: /Expense/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Expense ObjExpense = db.Expenses.Find(id);
            if (ObjExpense == null)
            {
                return HttpNotFound();
            }
            return View(ObjExpense);
        }

        // POST: /Expense/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {

                Expense ObjExpense = db.Expenses.Find(id);
                db.Expenses.Remove(ObjExpense);
                db.SaveChanges();

                sb.Append("Sumitted");
                return Content(sb.ToString());

            }
            catch (Exception ex)
            {
                sb.Append("Error :" + ex.Message);
            }

            return Content(sb.ToString());

        }
        // GET: /Expense/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        {
            Expense ObjExpense = db.Expenses.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.ExpenseHeadId = new SelectList(db.LedgerHeads, "Id", "Head", ObjExpense.ExpenseHeadId);
                ViewBag.PaymentMethodId = new SelectList(db.PaymentMethods, "Id", "Name", ObjExpense.PaymentMethodId);

            }

            return View(ObjExpense);
        }

        // POST: /Expense/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(Expense ObjExpense)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (ModelState.IsValid)
                {


                    db.Entry(ObjExpense).State = EntityState.Modified;
                    db.SaveChanges();

                    sb.Append("Sumitted");
                    return Content(sb.ToString());
                }
                else
                {
                    foreach (var key in this.ViewData.ModelState.Keys)
                    {
                        foreach (var err in this.ViewData.ModelState[key].Errors)
                        {
                            sb.Append(err.ErrorMessage + "<br/>");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                sb.Append("Error :" + ex.Message);
            }

            return Content(sb.ToString());

        }

        private SIContext db = new SIContext();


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

