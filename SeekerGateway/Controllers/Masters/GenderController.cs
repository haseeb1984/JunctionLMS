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
    public class GenderController : BaseController
    { 
        // GET: /Gender/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET Gender/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.Genders.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.Name), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /Gender/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Gender ObjGender = db.Genders.Find(id);
            if (ObjGender == null)
            {
                return HttpNotFound();
            }
            return View(ObjGender);
        }
        // GET: /Gender/Create
        public ActionResult Create()
        {
             
             return View();
        }

        // POST: /Gender/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(Gender ObjGender )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Genders.Add(ObjGender);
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
        // GET: /Gender/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Gender ObjGender = db.Genders.Find(id);
            if (ObjGender == null)
            {
                return HttpNotFound();
            }
            
            return View(ObjGender);
        }

        // POST: /Gender/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(Gender ObjGender )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjGender).State = EntityState.Modified;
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
        // GET: /Gender/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Gender ObjGender = db.Genders.Find(id);
            if (ObjGender == null)
            {
                return HttpNotFound();
            }
            return View(ObjGender);
        }

        // POST: /Gender/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    Gender ObjGender = db.Genders.Find(id);
                    db.Genders.Remove(ObjGender);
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
        // GET: /Gender/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            Gender ObjGender = db.Genders.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                
            }
            
            return View(ObjGender);
        }

        // POST: /Gender/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(Gender ObjGender )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjGender).State = EntityState.Modified;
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
            var tak = db.Users.Where(i=>i.GenderId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.UserName),
                Convert.ToString(c.Password),
                Convert.ToString(c.FullName),
                Convert.ToString(c.Designation_DesignationId.Name),Convert.ToString(c.Phone),
                Convert.ToString(c.Address1),
                Convert.ToString(c.Address2),
                Convert.ToString(c.GenderId),
                Convert.ToString(c.BloodGroup),
                Convert.ToString(c.Religion),
                Convert.ToString(c.Role_RoleId.RoleName),Convert.ToString(c.Email),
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
         public ActionResult StudentGetGrid(int id=0)
        {
            var tak = db.Students.Where(i=>i.GenderId==id).ToArray();
             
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
                Convert.ToString(c.GenderId),
                Convert.ToString(c.BloodGroup),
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

