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
    public class ExamTermController : BaseController
    { 
        // GET: /ExamTerm/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET ExamTerm/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.ExamTerms.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.ExamTitle), 
            Convert.ToString(c.StartDate), 
            Convert.ToString(c.Note), 
            Convert.ToString(c.AddedBy), 
            Convert.ToString(c.DateAdded), 
            Convert.ToString(c.ModifiedBy), 
            Convert.ToString(c.DateModified), 
            Convert.ToString(c.SessionYear_RunningYearId.Name), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /ExamTerm/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExamTerm ObjExamTerm = db.ExamTerms.Find(id);
            if (ObjExamTerm == null)
            {
                return HttpNotFound();
            }
            return View(ObjExamTerm);
        }
        // GET: /ExamTerm/Create
        public ActionResult Create()
        {
             ViewBag.RunningYearId = new SelectList(db.SessionYears, "Id", "Name");

             return View();
        }

        // POST: /ExamTerm/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(ExamTerm ObjExamTerm )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.ExamTerms.Add(ObjExamTerm);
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
        // GET: /ExamTerm/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExamTerm ObjExamTerm = db.ExamTerms.Find(id);
            if (ObjExamTerm == null)
            {
                return HttpNotFound();
            }
            ViewBag.RunningYearId = new SelectList(db.SessionYears, "Id", "Name", ObjExamTerm.RunningYearId);

            return View(ObjExamTerm);
        }

        // POST: /ExamTerm/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(ExamTerm ObjExamTerm )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjExamTerm).State = EntityState.Modified;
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
        // GET: /ExamTerm/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExamTerm ObjExamTerm = db.ExamTerms.Find(id);
            if (ObjExamTerm == null)
            {
                return HttpNotFound();
            }
            return View(ObjExamTerm);
        }

        // POST: /ExamTerm/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    ExamTerm ObjExamTerm = db.ExamTerms.Find(id);
                    db.ExamTerms.Remove(ObjExamTerm);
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
        // GET: /ExamTerm/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            ExamTerm ObjExamTerm = db.ExamTerms.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.RunningYearId = new SelectList(db.SessionYears, "Id", "Name", ObjExamTerm.RunningYearId);

            }
            
            return View(ObjExamTerm);
        }

        // POST: /ExamTerm/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(ExamTerm ObjExamTerm )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjExamTerm).State = EntityState.Modified;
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
         public ActionResult ExamScheduleGetGrid(int id=0)
        {
            var tak = db.ExamSchedules.Where(i=>i.ExamTermId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.ExamTermId),
                Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.ExamDate),
                Convert.ToString(c.StartTime),
                Convert.ToString(c.EndTime),
                Convert.ToString(c.RoomNumber),
                Convert.ToString(c.Note),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult ExamSuggestionGetGrid(int id=0)
        {
            var tak = db.ExamSuggestions.Where(i=>i.ExamTermId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.SuggestionTitle),
                Convert.ToString(c.ExamTermId),
                Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.Suggestion),
                Convert.ToString(c.Note),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult ExamAttendanceGetGrid(int id=0)
        {
            var tak = db.ExamAttendances.Where(i=>i.ExamTermId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.ExamTermId),
                Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.IsPresent),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult ExamMarkGetGrid(int id=0)
        {
            var tak = db.ExamMarks.Where(i=>i.ExamTermId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.ExamTermId),
                Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.Section_SectionId.SectionName),Convert.ToString(c.Mark),
                Convert.ToString(c.MarkObtain),
                Convert.ToString(c.ExamGrade_ExamGradeId.GradeName),Convert.ToString(c.Remark),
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

