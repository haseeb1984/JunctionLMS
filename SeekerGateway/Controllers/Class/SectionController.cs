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
    public class SectionController : BaseController
    { 
        // GET: /Section/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET Section/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.Sections.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.Classes_ClassId.ClassName), 
            Convert.ToString(c.SectionName), 
            Convert.ToString(c.User_TeacherId.UserName), 
            Convert.ToString(c.Note), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /Section/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Section ObjSection = db.Sections.Find(id);
            if (ObjSection == null)
            {
                return HttpNotFound();
            }
            return View(ObjSection);
        }
        // GET: /Section/Create
        public ActionResult Create()
        {
             ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName");
ViewBag.TeacherId = new SelectList(db.Users, "Id", "UserName");

             return View();
        }

        // POST: /Section/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(Section ObjSection )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Sections.Add(ObjSection);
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
        // GET: /Section/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Section ObjSection = db.Sections.Find(id);
            if (ObjSection == null)
            {
                return HttpNotFound();
            }
            ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjSection.ClassId);
ViewBag.TeacherId = new SelectList(db.Users, "Id", "UserName", ObjSection.TeacherId);

            return View(ObjSection);
        }

        // POST: /Section/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(Section ObjSection )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjSection).State = EntityState.Modified;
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
        // GET: /Section/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Section ObjSection = db.Sections.Find(id);
            if (ObjSection == null)
            {
                return HttpNotFound();
            }
            return View(ObjSection);
        }

        // POST: /Section/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    Section ObjSection = db.Sections.Find(id);
                    db.Sections.Remove(ObjSection);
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
        // GET: /Section/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            Section ObjSection = db.Sections.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjSection.ClassId);
ViewBag.TeacherId = new SelectList(db.Users, "Id", "UserName", ObjSection.TeacherId);

            }
            
            return View(ObjSection);
        }

        // POST: /Section/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(Section ObjSection )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjSection).State = EntityState.Modified;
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
         public ActionResult ClassRoutineGetGrid(int id=0)
        {
            var tak = db.ClassRoutines.Where(i=>i.SectionId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.SectionId),
                Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.User_TeacherId.UserName),Convert.ToString(c.MDay_DayId.Name),Convert.ToString(c.StartTime),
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
            var tak = db.Students.Where(i=>i.SectionId==id).ToArray();
             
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
                Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.SectionId),
                Convert.ToString(c.RollNumber),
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
         public ActionResult ExamMarkGetGrid(int id=0)
        {
            var tak = db.ExamMarks.Where(i=>i.SectionId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.ExamTerm_ExamTermId.ExamTitle),Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.SectionId),
                Convert.ToString(c.Mark),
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
            var tak = db.Promotions.Where(i=>i.PromoteToSectionId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.SessionYear_RunningSessionId.Name),Convert.ToString(c.SessionYear_PromoteToSessionId.Name),Convert.ToString(c.Classes_CurrentClassId.ClassName),Convert.ToString(c.Classes_PromoteToClassId.ClassName),Convert.ToString(c.PromoteToSectionId),
                Convert.ToString(c.ExamMark_ExamMarkId.Remark),Convert.ToString(c.NextRollNumber),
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

