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
    public class SalaryPaymentController : BaseController
    { 
        // GET: /SalaryPayment/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET SalaryPayment/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.SalaryPayments.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.SalaryGrade_SalaryGradeId.Name), 
            Convert.ToString(c.BasicSalary), 
            Convert.ToString(c.HouseRent), 
            Convert.ToString(c.TransportAllowance), 
            Convert.ToString(c.MedicalAllowance), 
            Convert.ToString(c.OverTimeHourlyRate), 
            Convert.ToString(c.ProvidentFund), 
            Convert.ToString(c.HourlyRate), 
            Convert.ToString(c.TotalAllowance), 
            Convert.ToString(c.TotalDeduction), 
            Convert.ToString(c.GrossSalary), 
            Convert.ToString(c.NetSalary), 
            Convert.ToString(c.OverTimeTotalHour), 
            Convert.ToString(c.Bonus), 
            Convert.ToString(c.Penalty), 
            Convert.ToString(c.WhichMonth), 
            Convert.ToString(c.PaymentMethod_PaymentMethodId.Name), 
            Convert.ToString(c.LedgerHead_ExpenseId.Head), 
            Convert.ToString(c.Note), 
            Convert.ToString(c.AddedBy), 
            Convert.ToString(c.DateAdded), 
            Convert.ToString(c.ModifiedBy), 
            Convert.ToString(c.DateModified), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /SalaryPayment/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SalaryPayment ObjSalaryPayment = db.SalaryPayments.Find(id);
            if (ObjSalaryPayment == null)
            {
                return HttpNotFound();
            }
            return View(ObjSalaryPayment);
        }
        // GET: /SalaryPayment/Create
        public ActionResult Create()
        {
             ViewBag.SalaryGradeId = new SelectList(db.SalaryGrades, "Id", "Name");
ViewBag.PaymentMethodId = new SelectList(db.PaymentMethods, "Id", "Name");
ViewBag.ExpenseId = new SelectList(db.LedgerHeads, "Id", "Head");

             return View();
        }

        // POST: /SalaryPayment/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(SalaryPayment ObjSalaryPayment )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.SalaryPayments.Add(ObjSalaryPayment);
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
        // GET: /SalaryPayment/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SalaryPayment ObjSalaryPayment = db.SalaryPayments.Find(id);
            if (ObjSalaryPayment == null)
            {
                return HttpNotFound();
            }
            ViewBag.SalaryGradeId = new SelectList(db.SalaryGrades, "Id", "Name", ObjSalaryPayment.SalaryGradeId);
ViewBag.PaymentMethodId = new SelectList(db.PaymentMethods, "Id", "Name", ObjSalaryPayment.PaymentMethodId);
ViewBag.ExpenseId = new SelectList(db.LedgerHeads, "Id", "Head", ObjSalaryPayment.ExpenseId);

            return View(ObjSalaryPayment);
        }

        // POST: /SalaryPayment/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(SalaryPayment ObjSalaryPayment )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjSalaryPayment).State = EntityState.Modified;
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
        // GET: /SalaryPayment/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SalaryPayment ObjSalaryPayment = db.SalaryPayments.Find(id);
            if (ObjSalaryPayment == null)
            {
                return HttpNotFound();
            }
            return View(ObjSalaryPayment);
        }

        // POST: /SalaryPayment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    SalaryPayment ObjSalaryPayment = db.SalaryPayments.Find(id);
                    db.SalaryPayments.Remove(ObjSalaryPayment);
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
        // GET: /SalaryPayment/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            SalaryPayment ObjSalaryPayment = db.SalaryPayments.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.SalaryGradeId = new SelectList(db.SalaryGrades, "Id", "Name", ObjSalaryPayment.SalaryGradeId);
ViewBag.PaymentMethodId = new SelectList(db.PaymentMethods, "Id", "Name", ObjSalaryPayment.PaymentMethodId);
ViewBag.ExpenseId = new SelectList(db.LedgerHeads, "Id", "Head", ObjSalaryPayment.ExpenseId);

            }
            
            return View(ObjSalaryPayment);
        }

        // POST: /SalaryPayment/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(SalaryPayment ObjSalaryPayment )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjSalaryPayment).State = EntityState.Modified;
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

