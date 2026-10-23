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
    public class SubjectController : BaseController
    { 
        // GET: /Subject/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET Subject/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.Subjects.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.SubjectName), 
            Convert.ToString(c.SubjectCode), 
            Convert.ToString(c.AuthorName), 
            Convert.ToString(c.SubjectType_SubjectTypeId.Name), 
            Convert.ToString(c.Classes_ClassId.ClassName), 
            Convert.ToString(c.User_TeacherId.UserName), 
            Convert.ToString(c.PassMark), 
            Convert.ToString(c.FullMark), 
            Convert.ToString(c.Note), 
            Convert.ToString(c.AddedBy), 
            Convert.ToString(c.DateAdded), 
            Convert.ToString(c.ModifiedBy), 
            Convert.ToString(c.DateModified), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /Subject/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Subject ObjSubject = db.Subjects.Find(id);
            if (ObjSubject == null)
            {
                return HttpNotFound();
            }
            return View(ObjSubject);
        }
        // GET: /Subject/Create
        public ActionResult Create()
        {
             ViewBag.SubjectTypeId = new SelectList(db.SubjectTypes, "Id", "Name");
ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName");
ViewBag.TeacherId = new SelectList(db.Users, "Id", "UserName");

             return View();
        }

        // POST: /Subject/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(Subject ObjSubject )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Subjects.Add(ObjSubject);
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
        // GET: /Subject/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Subject ObjSubject = db.Subjects.Find(id);
            if (ObjSubject == null)
            {
                return HttpNotFound();
            }
            ViewBag.SubjectTypeId = new SelectList(db.SubjectTypes, "Id", "Name", ObjSubject.SubjectTypeId);
ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjSubject.ClassId);
ViewBag.TeacherId = new SelectList(db.Users, "Id", "UserName", ObjSubject.TeacherId);

            return View(ObjSubject);
        }

        // POST: /Subject/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(Subject ObjSubject )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjSubject).State = EntityState.Modified;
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
        // GET: /Subject/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Subject ObjSubject = db.Subjects.Find(id);
            if (ObjSubject == null)
            {
                return HttpNotFound();
            }
            return View(ObjSubject);
        }

        // POST: /Subject/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    Subject ObjSubject = db.Subjects.Find(id);
                    db.Subjects.Remove(ObjSubject);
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
        // GET: /Subject/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            Subject ObjSubject = db.Subjects.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.SubjectTypeId = new SelectList(db.SubjectTypes, "Id", "Name", ObjSubject.SubjectTypeId);
ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjSubject.ClassId);
ViewBag.TeacherId = new SelectList(db.Users, "Id", "UserName", ObjSubject.TeacherId);

            }
            
            return View(ObjSubject);
        }

        // POST: /Subject/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(Subject ObjSubject )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjSubject).State = EntityState.Modified;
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
         public ActionResult SyllabusGetGrid(int id=0)
        {
            var tak = db.Syllabuss.Where(i=>i.SubjectId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Title),
                Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.SubjectId),
                Convert.ToString(c.SyllabusFile),
                Convert.ToString(c.ExtraNote),
                Convert.ToString(c.SessionYear_RunningYearId.Name),Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult ClassRoutineGetGrid(int id=0)
        {
            var tak = db.ClassRoutines.Where(i=>i.SubjectId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.Section_SectionId.SectionName),Convert.ToString(c.SubjectId),
                Convert.ToString(c.User_TeacherId.UserName),Convert.ToString(c.MDay_DayId.Name),Convert.ToString(c.StartTime),
                Convert.ToString(c.EndTime),
                Convert.ToString(c.RoomNumber),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult AssignmentGetGrid(int id=0)
        {
            var tak = db.Assignments.Where(i=>i.SubjectId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.AssignmentTitle),
                Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.SubjectId),
                Convert.ToString(c.Deadline),
                Convert.ToString(c.AssignmentFile),
                Convert.ToString(c.Note),
                Convert.ToString(c.SessionYear_RunningYearId.Name),Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult ExamScheduleGetGrid(int id=0)
        {
            var tak = db.ExamSchedules.Where(i=>i.SubjectId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.ExamTerm_ExamTermId.ExamTitle),Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.SubjectId),
                Convert.ToString(c.ExamDate),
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
            var tak = db.ExamSuggestions.Where(i=>i.SubjectId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.SuggestionTitle),
                Convert.ToString(c.ExamTerm_ExamTermId.ExamTitle),Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.SubjectId),
                Convert.ToString(c.Suggestion),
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
            var tak = db.ExamAttendances.Where(i=>i.SubjectId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.ExamTerm_ExamTermId.ExamTitle),Convert.ToString(c.SubjectId),
                Convert.ToString(c.IsPresent),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult ExamMarkGetGrid(int id=0)
        {
            var tak = db.ExamMarks.Where(i=>i.SubjectId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.ExamTerm_ExamTermId.ExamTitle),Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.SubjectId),
                Convert.ToString(c.Section_SectionId.SectionName),Convert.ToString(c.Mark),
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

