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
    public class SessionYearController : BaseController
    { 
        // GET: /SessionYear/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET SessionYear/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.SessionYears.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.Name), 
            Convert.ToString(c.Details), 
            Convert.ToString(c.IsRunning), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /SessionYear/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SessionYear ObjSessionYear = db.SessionYears.Find(id);
            if (ObjSessionYear == null)
            {
                return HttpNotFound();
            }
            return View(ObjSessionYear);
        }
        // GET: /SessionYear/Create
        public ActionResult Create()
        {
             
             return View();
        }

        // POST: /SessionYear/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(SessionYear ObjSessionYear )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.SessionYears.Add(ObjSessionYear);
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
        // GET: /SessionYear/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SessionYear ObjSessionYear = db.SessionYears.Find(id);
            if (ObjSessionYear == null)
            {
                return HttpNotFound();
            }
            
            return View(ObjSessionYear);
        }

        // POST: /SessionYear/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(SessionYear ObjSessionYear )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjSessionYear).State = EntityState.Modified;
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
        // GET: /SessionYear/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SessionYear ObjSessionYear = db.SessionYears.Find(id);
            if (ObjSessionYear == null)
            {
                return HttpNotFound();
            }
            return View(ObjSessionYear);
        }

        // POST: /SessionYear/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    SessionYear ObjSessionYear = db.SessionYears.Find(id);
                    db.SessionYears.Remove(ObjSessionYear);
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
        // GET: /SessionYear/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            SessionYear ObjSessionYear = db.SessionYears.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                
            }
            
            return View(ObjSessionYear);
        }

        // POST: /SessionYear/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(SessionYear ObjSessionYear )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjSessionYear).State = EntityState.Modified;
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
         public ActionResult AppSettingGetGrid(int id=0)
        {
            var tak = db.AppSettings.Where(i=>i.RunningYearId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.SchoolName),
                Convert.ToString(c.Address),
                Convert.ToString(c.Phone),
                Convert.ToString(c.Fax),
                Convert.ToString(c.Email),
                Convert.ToString(c.Currency),
                Convert.ToString(c.CurrencySymbol),
                Convert.ToString(c.Language_LanguageId.Name),Convert.ToString(c.Logo),
                Convert.ToString(c.RunningYearId),
                Convert.ToString(c.Location),
                Convert.ToString(c.Facebook),
                Convert.ToString(c.Twitter),
                Convert.ToString(c.Linkedin),
                Convert.ToString(c.GooglePlus),
                Convert.ToString(c.Youtube),
                Convert.ToString(c.Instagram),
                Convert.ToString(c.Pinterest),
                Convert.ToString(c.Footer),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult SyllabusGetGrid(int id=0)
        {
            var tak = db.Syllabuss.Where(i=>i.RunningYearId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Title),
                Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.SyllabusFile),
                Convert.ToString(c.ExtraNote),
                Convert.ToString(c.RunningYearId),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult AssignmentGetGrid(int id=0)
        {
            var tak = db.Assignments.Where(i=>i.RunningYearId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.AssignmentTitle),
                Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.Deadline),
                Convert.ToString(c.AssignmentFile),
                Convert.ToString(c.Note),
                Convert.ToString(c.RunningYearId),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult ExamTermGetGrid(int id=0)
        {
            var tak = db.ExamTerms.Where(i=>i.RunningYearId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.ExamTitle),
                Convert.ToString(c.StartDate),
                Convert.ToString(c.Note),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                Convert.ToString(c.RunningYearId),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult PromotionGetGrid(int id=0)
        {
            var tak = db.Promotions.Where(i=>i.PromoteToSessionId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.RunningSessionId),
                Convert.ToString(c.PromoteToSessionId),
                Convert.ToString(c.Classes_CurrentClassId.ClassName),Convert.ToString(c.Classes_PromoteToClassId.ClassName),Convert.ToString(c.Section_PromoteToSectionId.SectionName),Convert.ToString(c.ExamMark_ExamMarkId.Remark),Convert.ToString(c.NextRollNumber),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult PromotionGetGrid1(int id=0)
        {
            var tak = db.Promotions.Where(i=>i.PromoteToSessionId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.RunningSessionId),
                Convert.ToString(c.PromoteToSessionId),
                Convert.ToString(c.Classes_CurrentClassId.ClassName),Convert.ToString(c.Classes_PromoteToClassId.ClassName),Convert.ToString(c.Section_PromoteToSectionId.SectionName),Convert.ToString(c.ExamMark_ExamMarkId.Remark),Convert.ToString(c.NextRollNumber),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult IncomeGetGrid(int id=0)
        {
            var tak = db.Incomes.Where(i=>i.RunningYearId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.LedgerHead_IncomeHeadId.Head),Convert.ToString(c.PaymentMethod_PaymentMethodId.Name),Convert.ToString(c.Amount),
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

