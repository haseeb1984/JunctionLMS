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
    public class IncomeController : BaseController
    { 
        // GET: /Income/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET Income/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.Incomes.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.LedgerHead_IncomeHeadId.Head), 
            Convert.ToString(c.PaymentMethod_PaymentMethodId.Name), 
            Convert.ToString(c.Amount), 
            Convert.ToString(c.Dated), 
            Convert.ToString(c.SessionYear_RunningYearId.Name), 
            Convert.ToString(c.Note), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /Income/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Income ObjIncome = db.Incomes.Find(id);
            if (ObjIncome == null)
            {
                return HttpNotFound();
            }
            return View(ObjIncome);
        }
        // GET: /Income/Create
        public ActionResult Create()
        {
             ViewBag.IncomeHeadId = new SelectList(db.LedgerHeads, "Id", "Head");
ViewBag.PaymentMethodId = new SelectList(db.PaymentMethods, "Id", "Name");
ViewBag.RunningYearId = new SelectList(db.SessionYears, "Id", "Name");

             return View();
        }

        // POST: /Income/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(Income ObjIncome )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Incomes.Add(ObjIncome);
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
        // GET: /Income/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Income ObjIncome = db.Incomes.Find(id);
            if (ObjIncome == null)
            {
                return HttpNotFound();
            }
            ViewBag.IncomeHeadId = new SelectList(db.LedgerHeads, "Id", "Head", ObjIncome.IncomeHeadId);
ViewBag.PaymentMethodId = new SelectList(db.PaymentMethods, "Id", "Name", ObjIncome.PaymentMethodId);
ViewBag.RunningYearId = new SelectList(db.SessionYears, "Id", "Name", ObjIncome.RunningYearId);

            return View(ObjIncome);
        }

        // POST: /Income/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(Income ObjIncome )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjIncome).State = EntityState.Modified;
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
        // GET: /Income/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Income ObjIncome = db.Incomes.Find(id);
            if (ObjIncome == null)
            {
                return HttpNotFound();
            }
            return View(ObjIncome);
        }

        // POST: /Income/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    Income ObjIncome = db.Incomes.Find(id);
                    db.Incomes.Remove(ObjIncome);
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
        // GET: /Income/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            Income ObjIncome = db.Incomes.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.IncomeHeadId = new SelectList(db.LedgerHeads, "Id", "Head", ObjIncome.IncomeHeadId);
ViewBag.PaymentMethodId = new SelectList(db.PaymentMethods, "Id", "Name", ObjIncome.PaymentMethodId);
ViewBag.RunningYearId = new SelectList(db.SessionYears, "Id", "Name", ObjIncome.RunningYearId);

            }
            
            return View(ObjIncome);
        }

        // POST: /Income/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(Income ObjIncome )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjIncome).State = EntityState.Modified;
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

