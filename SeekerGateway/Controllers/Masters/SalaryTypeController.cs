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
    public class SalaryTypeController : BaseController
    { 
        // GET: /SalaryType/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET SalaryType/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.SalaryTypes.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.Name), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /SalaryType/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SalaryType ObjSalaryType = db.SalaryTypes.Find(id);
            if (ObjSalaryType == null)
            {
                return HttpNotFound();
            }
            return View(ObjSalaryType);
        }
        // GET: /SalaryType/Create
        public ActionResult Create()
        {
             
             return View();
        }

        // POST: /SalaryType/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(SalaryType ObjSalaryType )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.SalaryTypes.Add(ObjSalaryType);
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
        // GET: /SalaryType/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SalaryType ObjSalaryType = db.SalaryTypes.Find(id);
            if (ObjSalaryType == null)
            {
                return HttpNotFound();
            }
            
            return View(ObjSalaryType);
        }

        // POST: /SalaryType/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(SalaryType ObjSalaryType )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjSalaryType).State = EntityState.Modified;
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
        // GET: /SalaryType/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SalaryType ObjSalaryType = db.SalaryTypes.Find(id);
            if (ObjSalaryType == null)
            {
                return HttpNotFound();
            }
            return View(ObjSalaryType);
        }

        // POST: /SalaryType/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    SalaryType ObjSalaryType = db.SalaryTypes.Find(id);
                    db.SalaryTypes.Remove(ObjSalaryType);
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
        // GET: /SalaryType/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            SalaryType ObjSalaryType = db.SalaryTypes.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                
            }
            
            return View(ObjSalaryType);
        }

        // POST: /SalaryType/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(SalaryType ObjSalaryType )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjSalaryType).State = EntityState.Modified;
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
            var tak = db.Users.Where(i=>i.SalaryTypeId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.UserName),
                Convert.ToString(c.Password),
                Convert.ToString(c.FullName),
                Convert.ToString(c.Designation_DesignationId.Name),Convert.ToString(c.Phone),
                Convert.ToString(c.Address1),
                Convert.ToString(c.Address2),
                Convert.ToString(c.Gender_GenderId.Name),Convert.ToString(c.BloodGroup),
                Convert.ToString(c.Religion),
                Convert.ToString(c.Role_RoleId.RoleName),Convert.ToString(c.Email),
                Convert.ToString(c.DateOfBirth),
                Convert.ToString(c.DateOfJoining),
                Convert.ToString(c.ProfilePicture),
                Convert.ToString(c.Resume),
                Convert.ToString(c.SalaryGrade_SalaryGradeId.Name),Convert.ToString(c.SalaryTypeId),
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

