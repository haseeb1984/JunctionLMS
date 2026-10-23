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
    public class UserController : BaseController
    {
        // GET: /User/
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Employee()
        {
            return View();
        }

        // GET User/GetGrid
        public ActionResult GetGrid(string Id="")
        {
            var tak = db.Users.Where(i=>i.Role_RoleId.RoleName==Id).AsQueryable();
            if(Id=="")
                tak = db.Users.Where(i =>i.RoleId>4).AsQueryable();

            var result = from c in tak.ToArray()
                         select new string[] { c.Id.ToString(), Convert.ToString(c.Id),
            Convert.ToString(c.UserName),
            Convert.ToString(c.Password),
            Convert.ToString(c.FullName),
            Convert.ToString(c.Designation_DesignationId.Name),
            Convert.ToString(c.Phone),
            Convert.ToString(c.Address1),
            Convert.ToString(c.Address2),
            Convert.ToString(c.Gender_GenderId.Name),
            Convert.ToString(c.BloodGroup),
            Convert.ToString(c.Religion),
            Convert.ToString(c.Role_RoleId.RoleName),
            Convert.ToString(c.Email),
            Convert.ToString(c.DateOfBirth),
            Convert.ToString(c.DateOfJoining),
            Convert.ToString(c.ProfilePicture),
            Convert.ToString(c.Resume),
            Convert.ToString(c.SalaryGrade_SalaryGradeId.Name),
            Convert.ToString(c.SalaryType_SalaryTypeId.Name),
            Convert.ToString(c.Facebook),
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
        // GET: /User/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User ObjUser = db.Users.Find(id);
            if (ObjUser == null)
            {
                return HttpNotFound();
            }
            return View(ObjUser);
        }
        // GET: /User/Create
        public ActionResult Create()
        {
            ViewBag.DesignationId = new SelectList(db.Designations, "Id", "Name");
            ViewBag.GenderId = new SelectList(db.Genders, "Id", "Name");
            ViewBag.RoleId = new SelectList(db.Roles, "Id", "RoleName");
            ViewBag.SalaryGradeId = new SelectList(db.SalaryGrades, "Id", "Name");
            ViewBag.SalaryTypeId = new SelectList(db.SalaryTypes, "Id", "Name");

            return View();
        }

        // POST: /User/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(User ObjUser, HttpPostedFileBase ProfilePicture, string HideImage1, HttpPostedFileBase Resume, string HideImage2)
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
                        ObjUser.ProfilePicture = fileName;
                    }
                    else
                    {
                        ObjUser.ProfilePicture = HideImage1;
                    }
                    if (Resume != null)
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(Resume, Server.MapPath("~/Uploads"));
                        ModelState.Clear();
                        ObjUser.Resume = fileName;
                    }
                    else
                    {
                        ObjUser.Resume = HideImage2;
                    }


                    db.Users.Add(ObjUser);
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
        // GET: /User/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User ObjUser = db.Users.Find(id);
            if (ObjUser == null)
            {
                return HttpNotFound();
            }
            ViewBag.DesignationId = new SelectList(db.Designations, "Id", "Name", ObjUser.DesignationId);
            ViewBag.GenderId = new SelectList(db.Genders, "Id", "Name", ObjUser.GenderId);
            ViewBag.RoleId = new SelectList(db.Roles, "Id", "RoleName", ObjUser.RoleId);
            ViewBag.SalaryGradeId = new SelectList(db.SalaryGrades, "Id", "Name", ObjUser.SalaryGradeId);
            ViewBag.SalaryTypeId = new SelectList(db.SalaryTypes, "Id", "Name", ObjUser.SalaryTypeId);

            return View(ObjUser);
        }

        // POST: /User/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(User ObjUser, HttpPostedFileBase ProfilePicture, string HideImage1, HttpPostedFileBase Resume, string HideImage2)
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
                        ObjUser.ProfilePicture = fileName;
                    }
                    else
                    {
                        ObjUser.ProfilePicture = HideImage1;
                    }
                    if (Resume != null)
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(Resume, Server.MapPath("~/Uploads"));
                        ModelState.Clear();
                        ObjUser.Resume = fileName;
                    }
                    else
                    {
                        ObjUser.Resume = HideImage2;
                    }


                    db.Entry(ObjUser).State = EntityState.Modified;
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
        // GET: /User/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User ObjUser = db.Users.Find(id);
            if (ObjUser == null)
            {
                return HttpNotFound();
            }
            return View(ObjUser);
        }

        // POST: /User/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {

                User ObjUser = db.Users.Find(id);
                db.Users.Remove(ObjUser);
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
        // GET: /User/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        {
            User ObjUser = db.Users.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.DesignationId = new SelectList(db.Designations, "Id", "Name", ObjUser.DesignationId);
                ViewBag.GenderId = new SelectList(db.Genders, "Id", "Name", ObjUser.GenderId);
                ViewBag.RoleId = new SelectList(db.Roles, "Id", "RoleName", ObjUser.RoleId);
                ViewBag.SalaryGradeId = new SelectList(db.SalaryGrades, "Id", "Name", ObjUser.SalaryGradeId);
                ViewBag.SalaryTypeId = new SelectList(db.SalaryTypes, "Id", "Name", ObjUser.SalaryTypeId);

            }

            return View(ObjUser);
        }

        // POST: /User/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(User ObjUser, HttpPostedFileBase ProfilePicture, string HideImage1, HttpPostedFileBase Resume, string HideImage2)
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
                        ObjUser.ProfilePicture = fileName;
                    }
                    else
                    {
                        ObjUser.ProfilePicture = HideImage1;
                    }
                    if (Resume != null)
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(Resume, Server.MapPath("~/Uploads"));
                        ModelState.Clear();
                        ObjUser.Resume = fileName;
                    }
                    else
                    {
                        ObjUser.Resume = HideImage2;
                    }


                    db.Entry(ObjUser).State = EntityState.Modified;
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
        public ActionResult RoleUserGetGrid(int id = 0)
        {
            var tak = db.RoleUsers.Where(i => i.UserId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Role_RoleId.RoleName),Convert.ToString(c.UserId),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult MenuPermissionGetGrid(int id = 0)
        {
            var tak = db.MenuPermissions.Where(i => i.UserId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Menu_MenuId.MenuText),Convert.ToString(c.Role_RoleId.RoleName),Convert.ToString(c.UserId),
                Convert.ToString(c.SortOrder),
                Convert.ToString(c.IsCreate),
                Convert.ToString(c.IsRead),
                Convert.ToString(c.IsUpdate),
                Convert.ToString(c.IsDelete),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ClassesGetGrid(int id = 0)
        {
            var tak = db.Classess.Where(i => i.TeacherId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.ClassName),
                Convert.ToString(c.AliasName),
                Convert.ToString(c.TeacherId),
                Convert.ToString(c.MonthlyTutionFee),
                Convert.ToString(c.AdmissionFee),
                Convert.ToString(c.ExamFee),
                Convert.ToString(c.CertificateFee),
                Convert.ToString(c.Note),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult SectionGetGrid(int id = 0)
        {
            var tak = db.Sections.Where(i => i.TeacherId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.SectionName),
                Convert.ToString(c.TeacherId),
                Convert.ToString(c.Note),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult SubjectGetGrid(int id = 0)
        {
            var tak = db.Subjects.Where(i => i.TeacherId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.SubjectName),
                Convert.ToString(c.SubjectCode),
                Convert.ToString(c.AuthorName),
                Convert.ToString(c.SubjectType_SubjectTypeId.Name),Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.TeacherId),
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
        public ActionResult ClassRoutineGetGrid(int id = 0)
        {
            var tak = db.ClassRoutines.Where(i => i.TeacherId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.Section_SectionId.SectionName),Convert.ToString(c.Subject_SubjectId.SubjectName),Convert.ToString(c.TeacherId),
                Convert.ToString(c.MDay_DayId.Name),Convert.ToString(c.StartTime),
                Convert.ToString(c.EndTime),
                Convert.ToString(c.RoomNumber),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult UserAttendanceGetGrid(int id = 0)
        {
            var tak = db.UserAttendances.Where(i => i.UserId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.UserId),
                Convert.ToString(c.IsPresent),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult LibraryMemberGetGrid(int id = 0)
        {
            var tak = db.LibraryMembers.Where(i => i.UserId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.LibraryId),
                Convert.ToString(c.UserId),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult TransportMemberGetGrid(int id = 0)
        {
            var tak = db.TransportMembers.Where(i => i.UserId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.TransportRoute_TransportRouteId.TransportRouteTitle),Convert.ToString(c.UserId),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult HostelMemberGetGrid(int id = 0)
        {
            var tak = db.HostelMembers.Where(i => i.UserId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.HostelRoom_HostelRoomId.RoomNo),Convert.ToString(c.UserId),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult MyDocumentGetGrid(int id = 0)
        {
            var tak = db.MyDocuments.Where(i => i.UserId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.UserId),
                Convert.ToString(c.Student_StudentId.FullName),Convert.ToString(c.Title),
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

