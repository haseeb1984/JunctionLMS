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
    public class PaymentMethodController : BaseController
    { 
        // GET: /PaymentMethod/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET PaymentMethod/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.PaymentMethods.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.Name), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /PaymentMethod/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PaymentMethod ObjPaymentMethod = db.PaymentMethods.Find(id);
            if (ObjPaymentMethod == null)
            {
                return HttpNotFound();
            }
            return View(ObjPaymentMethod);
        }
        // GET: /PaymentMethod/Create
        public ActionResult Create()
        {
             
             return View();
        }

        // POST: /PaymentMethod/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(PaymentMethod ObjPaymentMethod )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.PaymentMethods.Add(ObjPaymentMethod);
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
        // GET: /PaymentMethod/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PaymentMethod ObjPaymentMethod = db.PaymentMethods.Find(id);
            if (ObjPaymentMethod == null)
            {
                return HttpNotFound();
            }
            
            return View(ObjPaymentMethod);
        }

        // POST: /PaymentMethod/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(PaymentMethod ObjPaymentMethod )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjPaymentMethod).State = EntityState.Modified;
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
        // GET: /PaymentMethod/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PaymentMethod ObjPaymentMethod = db.PaymentMethods.Find(id);
            if (ObjPaymentMethod == null)
            {
                return HttpNotFound();
            }
            return View(ObjPaymentMethod);
        }

        // POST: /PaymentMethod/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    PaymentMethod ObjPaymentMethod = db.PaymentMethods.Find(id);
                    db.PaymentMethods.Remove(ObjPaymentMethod);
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
        // GET: /PaymentMethod/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            PaymentMethod ObjPaymentMethod = db.PaymentMethods.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                
            }
            
            return View(ObjPaymentMethod);
        }

        // POST: /PaymentMethod/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(PaymentMethod ObjPaymentMethod )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjPaymentMethod).State = EntityState.Modified;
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
         public ActionResult SalaryPaymentGetGrid(int id=0)
        {
            var tak = db.SalaryPayments.Where(i=>i.PaymentMethodId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.SalaryGrade_SalaryGradeId.Name),Convert.ToString(c.BasicSalary),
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
                Convert.ToString(c.PaymentMethodId),
                Convert.ToString(c.LedgerHead_ExpenseId.Head),Convert.ToString(c.Note),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult IncomeGetGrid(int id=0)
        {
            var tak = db.Incomes.Where(i=>i.PaymentMethodId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.LedgerHead_IncomeHeadId.Head),Convert.ToString(c.PaymentMethodId),
                Convert.ToString(c.Amount),
                Convert.ToString(c.Dated),
                Convert.ToString(c.SessionYear_RunningYearId.Name),Convert.ToString(c.Note),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult ExpenseGetGrid(int id=0)
        {
            var tak = db.Expenses.Where(i=>i.PaymentMethodId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.LedgerHead_ExpenseHeadId.Head),Convert.ToString(c.PaymentMethodId),
                Convert.ToString(c.Amount),
                Convert.ToString(c.Dated),
                Convert.ToString(c.RunningYearId),
                Convert.ToString(c.Note),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult InvoiceGetGrid(int id=0)
        {
            var tak = db.Invoices.Where(i=>i.PaymentMethodId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.FromSchool),
                Convert.ToString(c.Student_ToStudentId.FullName),Convert.ToString(c.Dated),
                Convert.ToString(c.PaymentMethodId),
                Convert.ToString(c.SubTotal),
                Convert.ToString(c.Discount),
                Convert.ToString(c.PaymentStatus),
                Convert.ToString(c.DueAmount),
                Convert.ToString(c.Total),
                Convert.ToString(c.FeesHead),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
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

