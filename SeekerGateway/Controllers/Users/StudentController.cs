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
    public class StudentController : BaseController
    {
        // GET: /Student/
        public ActionResult Index()
        {
            return View();
        }

        // GET Student/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.Students.ToArray();

            var result = from c in tak
                         select new string[] { c.Id.ToString(), Convert.ToString(c.Id),
            Convert.ToString(c.FullName),
            Convert.ToString(c.Guardian_GuardianId.FullName),
            Convert.ToString(c.PhoneNumber),
            Convert.ToString(c.DateOfBirth),
            Convert.ToString(c.Address1),
            Convert.ToString(c.Address2),
            Convert.ToString(c.Religion),
            Convert.ToString(c.Role_RoleId.RoleName),
            Convert.ToString(c.Email),
            Convert.ToString(c.Password),
            Convert.ToString(c.ProfilePicture),
            Convert.ToString(c.Gender_GenderId.Name),
            Convert.ToString(c.BloodGroup),
            Convert.ToString(c.Classes_ClassId.ClassName),
            Convert.ToString(c.Section_SectionId.SectionName),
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
        // GET: /Student/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student ObjStudent = db.Students.Find(id);
            if (ObjStudent == null)
            {
                return HttpNotFound();
            }
            return View(ObjStudent);
        }
        // GET: /Student/Create
        public ActionResult Create()
        {
            ViewBag.GuardianId = new SelectList(db.Guardians, "Id", "FullName");
            ViewBag.RoleId = new SelectList(db.Roles, "Id", "RoleName", 4);
            ViewBag.GenderId = new SelectList(db.Genders, "Id", "Name");
            ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName");
            ViewBag.SectionId = new SelectList(db.Sections, "Id", "SectionName");

            return View();
        }

        // POST: /Student/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(Student ObjStudent, HttpPostedFileBase ProfilePicture, string HideImage1)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (ModelState.IsValid)
                {
                    if (ProfilePicture != null)
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(ProfilePicture, Server.MapPath("~/Uploads"));
                        ModelState.Clear();
                        ObjStudent.ProfilePicture = fileName;
                    }
                    else
                    {
                        ObjStudent.ProfilePicture = HideImage1;
                    }


                    db.Students.Add(ObjStudent);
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
        // GET: /Student/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student ObjStudent = db.Students.Find(id);
            if (ObjStudent == null)
            {
                return HttpNotFound();
            }
            ViewBag.GuardianId = new SelectList(db.Guardians, "Id", "FullName", ObjStudent.GuardianId);
            ViewBag.RoleId = new SelectList(db.Roles, "Id", "RoleName", ObjStudent.RoleId);
            ViewBag.GenderId = new SelectList(db.Genders, "Id", "Name", ObjStudent.GenderId);
            ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjStudent.ClassId);
            ViewBag.SectionId = new SelectList(db.Sections, "Id", "SectionName", ObjStudent.SectionId);

            return View(ObjStudent);
        }

        // POST: /Student/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(Student ObjStudent, HttpPostedFileBase ProfilePicture, string HideImage1)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (ModelState.IsValid)
                {
                    if (ProfilePicture != null)
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(ProfilePicture, Server.MapPath("~/Uploads"));
                        ModelState.Clear();
                        ObjStudent.ProfilePicture = fileName;
                    }
                    else
                    {
                        ObjStudent.ProfilePicture = HideImage1;
                    }


                    db.Entry(ObjStudent).State = EntityState.Modified;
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
        // GET: /Student/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student ObjStudent = db.Students.Find(id);
            if (ObjStudent == null)
            {
                return HttpNotFound();
            }
            return View(ObjStudent);
        }

        // POST: /Student/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {

                Student ObjStudent = db.Students.Find(id);
                db.Students.Remove(ObjStudent);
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
        // GET: /Student/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        {
            Student ObjStudent = db.Students.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.GuardianId = new SelectList(db.Guardians, "Id", "FullName", ObjStudent.GuardianId);
                ViewBag.RoleId = new SelectList(db.Roles, "Id", "RoleName", ObjStudent.RoleId);
                ViewBag.GenderId = new SelectList(db.Genders, "Id", "Name", ObjStudent.GenderId);
                ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjStudent.ClassId);
                ViewBag.SectionId = new SelectList(db.Sections, "Id", "SectionName", ObjStudent.SectionId);

            }

            return View(ObjStudent);
        }

        // POST: /Student/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(Student ObjStudent, HttpPostedFileBase ProfilePicture, string HideImage1)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (ModelState.IsValid)
                {
                    if (ProfilePicture != null)
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(ProfilePicture, Server.MapPath("~/Uploads"));
                        ModelState.Clear();
                        ObjStudent.ProfilePicture = fileName;
                    }
                    else
                    {
                        ObjStudent.ProfilePicture = HideImage1;
                    }


                    db.Entry(ObjStudent).State = EntityState.Modified;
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
        public ActionResult StudentAttendanceGetGrid(int id = 0)
        {
            var tak = db.StudentAttendances.Where(i => i.StudentId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.StudentId),
                Convert.ToString(c.IsPresent),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ExamAttendanceGetGrid(int id = 0)
        {
            var tak = db.ExamAttendances.Where(i => i.StudentId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.StudentId),
                Convert.ToString(c.ExamTerm_ExamTermId.ExamTitle),Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.IsPresent),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ExamMarkGetGrid(int id = 0)
        {
            var tak = db.ExamMarks.Where(i => i.StudentId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.StudentId),
                Convert.ToString(c.ExamTerm_ExamTermId.ExamTitle),Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.Section_SectionId.SectionName),Convert.ToString(c.Mark),
                Convert.ToString(c.MarkObtain),
                Convert.ToString(c.ExamGrade_ExamGradeId.GradeName),Convert.ToString(c.Remark),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult PromotionGetGrid(int id = 0)
        {
            var tak = db.Promotions.Where(i => i.StudentId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.StudentId),
                Convert.ToString(c.SessionYear_RunningSessionId.Name),Convert.ToString(c.SessionYear_PromoteToSessionId.Name),Convert.ToString(c.Classes_CurrentClassId.ClassName),Convert.ToString(c.Classes_PromoteToClassId.ClassName),Convert.ToString(c.Section_PromoteToSectionId.SectionName),Convert.ToString(c.ExamMark_ExamMarkId.Remark),Convert.ToString(c.NextRollNumber),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult LibraryMemberGetGrid(int id = 0)
        {
            var tak = db.LibraryMembers.Where(i => i.StudentId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.LibraryId),
                Convert.ToString(c.User_UserId.UserName),Convert.ToString(c.StudentId),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult TransportMemberGetGrid(int id = 0)
        {
            var tak = db.TransportMembers.Where(i => i.StudentId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.TransportRoute_TransportRouteId.TransportRouteTitle),Convert.ToString(c.User_UserId.UserName),Convert.ToString(c.StudentId),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult HostelMemberGetGrid(int id = 0)
        {
            var tak = db.HostelMembers.Where(i => i.StudentId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.HostelRoom_HostelRoomId.RoomNo),Convert.ToString(c.User_UserId.UserName),Convert.ToString(c.StudentId),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult MyDocumentGetGrid(int id = 0)
        {
            var tak = db.MyDocuments.Where(i => i.StudentId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.User_UserId.UserName),Convert.ToString(c.StudentId),
                Convert.ToString(c.Title),
                Convert.ToString(c.FileName),
                Convert.ToString(c.FileExtension),
                Convert.ToString(c.FileSize),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult InvoiceGetGrid(int id = 0)
        {
            var tak = db.Invoices.Where(i => i.ToStudentId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.FromSchool),
                Convert.ToString(c.ToStudentId),
                Convert.ToString(c.Dated),
                Convert.ToString(c.PaymentMethod_PaymentMethodId.Name),Convert.ToString(c.SubTotal),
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

