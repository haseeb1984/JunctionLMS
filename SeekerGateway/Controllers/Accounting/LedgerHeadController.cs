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
    public class LedgerHeadController : BaseController
    { 
        // GET: /LedgerHead/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET LedgerHead/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.LedgerHeads.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.Head), 
            Convert.ToString(c.Note), 
            Convert.ToString(c.ParentId),
 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /LedgerHead/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LedgerHead ObjLedgerHead = db.LedgerHeads.Find(id);
            if (ObjLedgerHead == null)
            {
                return HttpNotFound();
            }
            return View(ObjLedgerHead);
        }
        // GET: /LedgerHead/Create
        public ActionResult Create()
        {
             ViewBag.ParentId = new SelectList(db.LedgerHeads, "Id", "Head");

             return View();
        }

        // POST: /LedgerHead/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(LedgerHead ObjLedgerHead )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.LedgerHeads.Add(ObjLedgerHead);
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
        // GET: /LedgerHead/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LedgerHead ObjLedgerHead = db.LedgerHeads.Find(id);
            if (ObjLedgerHead == null)
            {
                return HttpNotFound();
            }
            ViewBag.ParentId = new SelectList(db.LedgerHeads, "Id", "Head", ObjLedgerHead.ParentId);

            return View(ObjLedgerHead);
        }

        // POST: /LedgerHead/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(LedgerHead ObjLedgerHead )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjLedgerHead).State = EntityState.Modified;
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
        // GET: /LedgerHead/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LedgerHead ObjLedgerHead = db.LedgerHeads.Find(id);
            if (ObjLedgerHead == null)
            {
                return HttpNotFound();
            }
            return View(ObjLedgerHead);
        }

        // POST: /LedgerHead/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    LedgerHead ObjLedgerHead = db.LedgerHeads.Find(id);
                    db.LedgerHeads.Remove(ObjLedgerHead);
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
        // GET: /LedgerHead/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            LedgerHead ObjLedgerHead = db.LedgerHeads.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.ParentId = new SelectList(db.LedgerHeads, "Id", "Head", ObjLedgerHead.ParentId);

            }
            
            return View(ObjLedgerHead);
        }

        // POST: /LedgerHead/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(LedgerHead ObjLedgerHead )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjLedgerHead).State = EntityState.Modified;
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
            var tak = db.SalaryPayments.Where(i=>i.ExpenseId==id).ToArray();
             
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
                Convert.ToString(c.PaymentMethod_PaymentMethodId.Name),Convert.ToString(c.ExpenseId),
                Convert.ToString(c.Note),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult IncomeGetGrid(int id=0)
        {
            var tak = db.Incomes.Where(i=>i.IncomeHeadId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.IncomeHeadId),
                Convert.ToString(c.PaymentMethod_PaymentMethodId.Name),Convert.ToString(c.Amount),
                Convert.ToString(c.Dated),
                Convert.ToString(c.SessionYear_RunningYearId.Name),Convert.ToString(c.Note),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult ExpenseGetGrid(int id=0)
        {
            var tak = db.Expenses.Where(i=>i.ExpenseHeadId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.ExpenseHeadId),
                Convert.ToString(c.PaymentMethod_PaymentMethodId.Name),Convert.ToString(c.Amount),
                Convert.ToString(c.Dated),
                Convert.ToString(c.RunningYearId),
                Convert.ToString(c.Note),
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

