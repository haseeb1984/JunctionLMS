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
    public class RoleController : BaseController
    { 
        // GET: /Role/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET Role/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.Roles.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.RoleName), 
            Convert.ToString(c.IsActive), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /Role/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Role ObjRole = db.Roles.Find(id);
            if (ObjRole == null)
            {
                return HttpNotFound();
            }
            return View(ObjRole);
        }
        // GET: /Role/Create
        public ActionResult Create()
        {
             
             return View();
        }

        // POST: /Role/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(Role ObjRole )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Roles.Add(ObjRole);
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
        // GET: /Role/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Role ObjRole = db.Roles.Find(id);
            if (ObjRole == null)
            {
                return HttpNotFound();
            }
            
            return View(ObjRole);
        }

        // POST: /Role/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(Role ObjRole )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjRole).State = EntityState.Modified;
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
        // GET: /Role/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Role ObjRole = db.Roles.Find(id);
            if (ObjRole == null)
            {
                return HttpNotFound();
            }
            return View(ObjRole);
        }

        // POST: /Role/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    Role ObjRole = db.Roles.Find(id);
                    db.Roles.Remove(ObjRole);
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
        // GET: /Role/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            Role ObjRole = db.Roles.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                
            }
            
            return View(ObjRole);
        }

        // POST: /Role/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(Role ObjRole )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjRole).State = EntityState.Modified;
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
         public ActionResult RoleUserGetGrid(int id=0)
        {
            var tak = db.RoleUsers.Where(i=>i.RoleId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.RoleId),
                Convert.ToString(c.User_UserId.UserName), };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult MenuPermissionGetGrid(int id=0)
        {
            var tak = db.MenuPermissions.Where(i=>i.RoleId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Menu_MenuId.MenuText),Convert.ToString(c.RoleId),
                Convert.ToString(c.User_UserId.UserName),Convert.ToString(c.SortOrder),
                Convert.ToString(c.IsCreate),
                Convert.ToString(c.IsRead),
                Convert.ToString(c.IsUpdate),
                Convert.ToString(c.IsDelete),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult UserGetGrid(int id=0)
        {
            var tak = db.Users.Where(i=>i.RoleId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.UserName),
                Convert.ToString(c.Password),
                Convert.ToString(c.FullName),
                Convert.ToString(c.Designation_DesignationId.Name),Convert.ToString(c.Phone),
                Convert.ToString(c.Address1),
                Convert.ToString(c.Address2),
                Convert.ToString(c.Gender_GenderId.Name),Convert.ToString(c.BloodGroup),
                Convert.ToString(c.Religion),
                Convert.ToString(c.RoleId),
                Convert.ToString(c.Email),
                Convert.ToString(c.DateOfBirth),
                Convert.ToString(c.DateOfJoining),
                Convert.ToString(c.ProfilePicture),
                Convert.ToString(c.Resume),
                Convert.ToString(c.SalaryGrade_SalaryGradeId.Name),Convert.ToString(c.SalaryType_SalaryTypeId.Name),Convert.ToString(c.Facebook),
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
         public ActionResult GuardianGetGrid(int id=0)
        {
            var tak = db.Guardians.Where(i=>i.RoleId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.FullName),
                Convert.ToString(c.GuardianRelation_GuardianRelationId.Name),Convert.ToString(c.PhoneNumber),
                Convert.ToString(c.Profession),
                Convert.ToString(c.Address1),
                Convert.ToString(c.Address2),
                Convert.ToString(c.Religion),
                Convert.ToString(c.RoleId),
                Convert.ToString(c.Email),
                Convert.ToString(c.Password),
                Convert.ToString(c.ProfilePicture),
                Convert.ToString(c.About),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult StudentGetGrid(int id=0)
        {
            var tak = db.Students.Where(i=>i.RoleId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.FullName),
                Convert.ToString(c.Guardian_GuardianId.FullName),Convert.ToString(c.PhoneNumber),
                Convert.ToString(c.DateOfBirth),
                Convert.ToString(c.Address1),
                Convert.ToString(c.Address2),
                Convert.ToString(c.Religion),
                Convert.ToString(c.RoleId),
                Convert.ToString(c.Email),
                Convert.ToString(c.Password),
                Convert.ToString(c.ProfilePicture),
                Convert.ToString(c.Gender_GenderId.Name),Convert.ToString(c.BloodGroup),
                Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.Section_SectionId.SectionName),Convert.ToString(c.RollNumber),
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
         public ActionResult NoticeGetGrid(int id=0)
        {
            var tak = db.Notices.Where(i=>i.NoticeForRoleId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.Title),
                Convert.ToString(c.PublishDate),
                Convert.ToString(c.NoticeForRoleId),
                Convert.ToString(c.Details),
                Convert.ToString(c.AddedBy),
                Convert.ToString(c.DateAdded),
                Convert.ToString(c.ModifiedBy),
                Convert.ToString(c.DateModified),
                 };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
         public ActionResult EventGetGrid(int id=0)
        {
            var tak = db.Events.Where(i=>i.EventForRoleId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.EventTitle),
                Convert.ToString(c.EventForRoleId),
                Convert.ToString(c.EventPlace),
                Convert.ToString(c.FromDate),
                Convert.ToString(c.ToDate),
                Convert.ToString(c.EventImage),
                Convert.ToString(c.Details),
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

