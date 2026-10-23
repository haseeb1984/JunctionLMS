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
    public class SalaryGradeController : BaseController
    { 
        // GET: /SalaryGrade/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET SalaryGrade/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.SalaryGrades.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.Name), 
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
            Convert.ToString(c.ShortNote), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /SalaryGrade/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SalaryGrade ObjSalaryGrade = db.SalaryGrades.Find(id);
            if (ObjSalaryGrade == null)
            {
                return HttpNotFound();
            }
            return View(ObjSalaryGrade);
        }
        // GET: /SalaryGrade/Create
        public ActionResult Create()
        {
             
             return View();
        }

        // POST: /SalaryGrade/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(SalaryGrade ObjSalaryGrade )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.SalaryGrades.Add(ObjSalaryGrade);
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
        // GET: /SalaryGrade/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SalaryGrade ObjSalaryGrade = db.SalaryGrades.Find(id);
            if (ObjSalaryGrade == null)
            {
                return HttpNotFound();
            }
            
            return View(ObjSalaryGrade);
        }

        // POST: /SalaryGrade/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(SalaryGrade ObjSalaryGrade )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjSalaryGrade).State = EntityState.Modified;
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
        // GET: /SalaryGrade/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SalaryGrade ObjSalaryGrade = db.SalaryGrades.Find(id);
            if (ObjSalaryGrade == null)
            {
                return HttpNotFound();
            }
            return View(ObjSalaryGrade);
        }

        // POST: /SalaryGrade/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    SalaryGrade ObjSalaryGrade = db.SalaryGrades.Find(id);
                    db.SalaryGrades.Remove(ObjSalaryGrade);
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
        // GET: /SalaryGrade/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            SalaryGrade ObjSalaryGrade = db.SalaryGrades.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                
            }
            
            return View(ObjSalaryGrade);
        }

        // POST: /SalaryGrade/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(SalaryGrade ObjSalaryGrade )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjSalaryGrade).State = EntityState.Modified;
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
         public ActionResult UserGetGrid(int id=0)
        {
            var tak = db.Users.Where(i=>i.SalaryGradeId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.UserName),
                Convert.ToString(c.Password),
                Convert.ToString(c.FullName),
                Convert.ToString(c.Designation_DesignationId.Name),Convert.ToString(c.Phone),
                Convert.ToString(c.Address1),
                Convert.ToString(c.Address2),
                Convert.ToString(c.Gender_GenderId.Name),Convert.ToString(c.BloodGroup),
                Convert.ToString(c.Religion),
                Convert.ToString(c.Role_RoleId.RoleName),Convert.ToString(c.Email),
                Convert.ToString(c.DateOfBirth),
                Convert.ToString(c.DateOfJoining),
                Convert.ToString(c.ProfilePicture),
                Convert.ToString(c.Resume),
                Convert.ToString(c.SalaryGradeId),
                Convert.ToString(c.SalaryType_SalaryTypeId.Name),Convert.ToString(c.Facebook),
                Convert.ToString(c.Linkedin),
                Convert.ToString(c.Twitter),
                Convert.ToString(c.Pinterest),
                Convert.ToString(c.Youtube),
                Convert.ToString(c.Instagram),
                Convert.ToString(c.GooglePlus),
                Convert.ToString(c.AboutUs),
                Convert.ToString(c.CanLogin),
                Convert.ToString(c.IsActive),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult SalaryPaymentGetGrid(int id=0)
        {
            var tak = db.SalaryPayments.Where(i=>i.SalaryGradeId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.SalaryGradeId),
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
                Convert.ToString(c.PaymentMethod_PaymentMethodId.Name),Convert.ToString(c.LedgerHead_ExpenseId.Head),Convert.ToString(c.Note),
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

