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
    public class ExamMarkController : BaseController
    { 
        // GET: /ExamMark/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET ExamMark/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.ExamMarks.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.Student_StudentId.FullName), 
            Convert.ToString(c.ExamTerm_ExamTermId.ExamTitle), 
            Convert.ToString(c.Classes_ClassId.ClassName), 
            Convert.ToString(c.Subject_SubjectId.SubjectName), 
            Convert.ToString(c.Section_SectionId.SectionName), 
            Convert.ToString(c.Mark), 
            Convert.ToString(c.MarkObtain), 
            Convert.ToString(c.ExamGrade_ExamGradeId.GradeName), 
            Convert.ToString(c.Remark), 
            Convert.ToString(c.AddedBy), 
            Convert.ToString(c.DateAdded), 
            Convert.ToString(c.ModifiedBy), 
            Convert.ToString(c.DateModified), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /ExamMark/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExamMark ObjExamMark = db.ExamMarks.Find(id);
            if (ObjExamMark == null)
            {
                return HttpNotFound();
            }
            return View(ObjExamMark);
        }
        // GET: /ExamMark/Create
        public ActionResult Create()
        {
             ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName");
ViewBag.ExamTermId = new SelectList(db.ExamTerms, "Id", "ExamTitle");
ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName");
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName");
ViewBag.SectionId = new SelectList(db.Sections, "Id", "SectionName");
ViewBag.ExamGradeId = new SelectList(db.ExamGrades, "Id", "GradeName");

             return View();
        }

        // POST: /ExamMark/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(ExamMark ObjExamMark )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.ExamMarks.Add(ObjExamMark);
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
        // GET: /ExamMark/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExamMark ObjExamMark = db.ExamMarks.Find(id);
            if (ObjExamMark == null)
            {
                return HttpNotFound();
            }
            ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName", ObjExamMark.StudentId);
ViewBag.ExamTermId = new SelectList(db.ExamTerms, "Id", "ExamTitle", ObjExamMark.ExamTermId);
ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjExamMark.ClassId);
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName", ObjExamMark.SubjectId);
ViewBag.SectionId = new SelectList(db.Sections, "Id", "SectionName", ObjExamMark.SectionId);
ViewBag.ExamGradeId = new SelectList(db.ExamGrades, "Id", "GradeName", ObjExamMark.ExamGradeId);

            return View(ObjExamMark);
        }

        // POST: /ExamMark/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(ExamMark ObjExamMark )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjExamMark).State = EntityState.Modified;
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
        // GET: /ExamMark/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExamMark ObjExamMark = db.ExamMarks.Find(id);
            if (ObjExamMark == null)
            {
                return HttpNotFound();
            }
            return View(ObjExamMark);
        }

        // POST: /ExamMark/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    ExamMark ObjExamMark = db.ExamMarks.Find(id);
                    db.ExamMarks.Remove(ObjExamMark);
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
        // GET: /ExamMark/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            ExamMark ObjExamMark = db.ExamMarks.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName", ObjExamMark.StudentId);
ViewBag.ExamTermId = new SelectList(db.ExamTerms, "Id", "ExamTitle", ObjExamMark.ExamTermId);
ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjExamMark.ClassId);
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName", ObjExamMark.SubjectId);
ViewBag.SectionId = new SelectList(db.Sections, "Id", "SectionName", ObjExamMark.SectionId);
ViewBag.ExamGradeId = new SelectList(db.ExamGrades, "Id", "GradeName", ObjExamMark.ExamGradeId);

            }
            
            return View(ObjExamMark);
        }

        // POST: /ExamMark/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(ExamMark ObjExamMark )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjExamMark).State = EntityState.Modified;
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
         public ActionResult PromotionGetGrid(int id=0)
        {
            var tak = db.Promotions.Where(i=>i.ExamMarkId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.SessionYear_RunningSessionId.Name),Convert.ToString(c.SessionYear_PromoteToSessionId.Name),Convert.ToString(c.Classes_CurrentClassId.ClassName),Convert.ToString(c.Classes_PromoteToClassId.ClassName),Convert.ToString(c.Section_PromoteToSectionId.SectionName),Convert.ToString(c.ExamMarkId),
                Convert.ToString(c.NextRollNumber),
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

