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
    public class ClassesController : BaseController
    { 
        // GET: /Classes/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET Classes/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.Classess.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.ClassName), 
            Convert.ToString(c.AliasName), 
            Convert.ToString(c.User_TeacherId.UserName), 
            Convert.ToString(c.MonthlyTutionFee), 
            Convert.ToString(c.AdmissionFee), 
            Convert.ToString(c.ExamFee), 
            Convert.ToString(c.CertificateFee), 
            Convert.ToString(c.Note), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /Classes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Classes ObjClasses = db.Classess.Find(id);
            if (ObjClasses == null)
            {
                return HttpNotFound();
            }
            return View(ObjClasses);
        }
        // GET: /Classes/Create
        public ActionResult Create()
        {
             ViewBag.TeacherId = new SelectList(db.Users.Where(i=>i.RoleId==3), "Id", "UserName");

             return View();
        }

        // POST: /Classes/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(Classes ObjClasses )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Classess.Add(ObjClasses);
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
        // GET: /Classes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Classes ObjClasses = db.Classess.Find(id);
            if (ObjClasses == null)
            {
                return HttpNotFound();
            }
            ViewBag.TeacherId = new SelectList(db.Users.Where(i => i.RoleId == 3), "Id", "UserName", ObjClasses.TeacherId);

            return View(ObjClasses);
        }

        // POST: /Classes/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(Classes ObjClasses )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjClasses).State = EntityState.Modified;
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
        // GET: /Classes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Classes ObjClasses = db.Classess.Find(id);
            if (ObjClasses == null)
            {
                return HttpNotFound();
            }
            return View(ObjClasses);
        }

        // POST: /Classes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    Classes ObjClasses = db.Classess.Find(id);
                    db.Classess.Remove(ObjClasses);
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
        // GET: /Classes/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            Classes ObjClasses = db.Classess.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.TeacherId = new SelectList(db.Users.Where(i => i.RoleId == 3), "Id", "UserName", ObjClasses.TeacherId);

            }
            
            return View(ObjClasses);
        }

        // POST: /Classes/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(Classes ObjClasses )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjClasses).State = EntityState.Modified;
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
         public ActionResult SectionGetGrid(int id=0)
        {
            var tak = db.Sections.Where(i=>i.ClassId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.ClassId),
                Convert.ToString(c.SectionName),
                Convert.ToString(c.User_TeacherId.UserName),Convert.ToString(c.Note),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult SubjectGetGrid(int id=0)
        {
            var tak = db.Subjects.Where(i=>i.ClassId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.SubjectName),
                Convert.ToString(c.SubjectCode),
                Convert.ToString(c.AuthorName),
                Convert.ToString(c.SubjectType_SubjectTypeId.Name),Convert.ToString(c.ClassId),
                Convert.ToString(c.User_TeacherId.UserName),Convert.ToString(c.PassMark),
                Convert.ToString(c.FullMark),
                Convert.ToString(c.Note),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult SyllabusGetGrid(int id=0)
        {
            var tak = db.Syllabuss.Where(i=>i.ClassId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Title),
                Convert.ToString(c.ClassId),
                Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.SyllabusFile),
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
            var tak = db.ClassRoutines.Where(i=>i.ClassId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.ClassId),
                Convert.ToString(c.Section_SectionId.SectionName),Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.User_TeacherId.UserName),Convert.ToString(c.MDay_DayId.Name),Convert.ToString(c.StartTime),
                Convert.ToString(c.EndTime),
                Convert.ToString(c.RoomNumber),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult StudentGetGrid(int id=0)
        {
            var tak = db.Students.Where(i=>i.ClassId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.FullName),
                Convert.ToString(c.Guardian_GuardianId.FullName),Convert.ToString(c.PhoneNumber),
                Convert.ToString(c.DateOfBirth),
                Convert.ToString(c.Address1),
                Convert.ToString(c.Address2),
                Convert.ToString(c.Religion),
                Convert.ToString(c.Role_RoleId.RoleName),Convert.ToString(c.Email),
                Convert.ToString(c.Password),
                Convert.ToString(c.ProfilePicture),
                Convert.ToString(c.Gender_GenderId.Name),Convert.ToString(c.BloodGroup),
                Convert.ToString(c.ClassId),
                Convert.ToString(c.Section_SectionId.SectionName),Convert.ToString(c.RollNumber),
                Convert.ToString(c.RegistrationNo),
                Convert.ToString(c.Discount),
                Convert.ToString(c.About),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult AssignmentGetGrid(int id=0)
        {
            var tak = db.Assignments.Where(i=>i.ClassId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.AssignmentTitle),
                Convert.ToString(c.ClassId),
                Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.Deadline),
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
            var tak = db.ExamSchedules.Where(i=>i.ClassId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.ExamTerm_ExamTermId.ExamTitle),Convert.ToString(c.ClassId),
                Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.ExamDate),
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
            var tak = db.ExamSuggestions.Where(i=>i.ClassId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.SuggestionTitle),
                Convert.ToString(c.ExamTerm_ExamTermId.ExamTitle),Convert.ToString(c.ClassId),
                Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.Suggestion),
                Convert.ToString(c.Note),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult ExamMarkGetGrid(int id=0)
        {
            var tak = db.ExamMarks.Where(i=>i.ClassId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.ExamTerm_ExamTermId.ExamTitle),Convert.ToString(c.ClassId),
                Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.Section_SectionId.SectionName),Convert.ToString(c.Mark),
                Convert.ToString(c.MarkObtain),
                Convert.ToString(c.ExamGrade_ExamGradeId.GradeName),Convert.ToString(c.Remark),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult PromotionGetGrid(int id=0)
        {
            var tak = db.Promotions.Where(i=>i.PromoteToClassId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.SessionYear_RunningSessionId.Name),Convert.ToString(c.SessionYear_PromoteToSessionId.Name),Convert.ToString(c.CurrentClassId),
                Convert.ToString(c.PromoteToClassId),
                Convert.ToString(c.Section_PromoteToSectionId.SectionName),Convert.ToString(c.ExamMark_ExamMarkId.Remark),Convert.ToString(c.NextRollNumber),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult PromotionGetGrid1(int id=0)
        {
            var tak = db.Promotions.Where(i=>i.PromoteToClassId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.SessionYear_RunningSessionId.Name),Convert.ToString(c.SessionYear_PromoteToSessionId.Name),Convert.ToString(c.CurrentClassId),
                Convert.ToString(c.PromoteToClassId),
                Convert.ToString(c.Section_PromoteToSectionId.SectionName),Convert.ToString(c.ExamMark_ExamMarkId.Remark),Convert.ToString(c.NextRollNumber),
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

