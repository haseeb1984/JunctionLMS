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
    public class ClassRoutineController : BaseController
    { 
        // GET: /ClassRoutine/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET ClassRoutine/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.ClassRoutines.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.Classes_ClassId.ClassName), 
            Convert.ToString(c.Section_SectionId.SectionName), 
            Convert.ToString(c.Subject_SubjectId.SubjectName), 
            Convert.ToString(c.User_TeacherId.UserName), 
            Convert.ToString(c.MDay_DayId.Name), 
            Convert.ToString(c.StartTime), 
            Convert.ToString(c.EndTime), 
            Convert.ToString(c.RoomNumber), 
            Convert.ToString(c.AddedBy), 
            Convert.ToString(c.DateAdded), 
            Convert.ToString(c.ModifiedBy), 
            Convert.ToString(c.DateModified), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /ClassRoutine/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ClassRoutine ObjClassRoutine = db.ClassRoutines.Find(id);
            if (ObjClassRoutine == null)
            {
                return HttpNotFound();
            }
            return View(ObjClassRoutine);
        }
        // GET: /ClassRoutine/Create
        public ActionResult Create()
        {
             ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName");
ViewBag.SectionId = new SelectList(db.Sections, "Id", "SectionName");
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName");
ViewBag.TeacherId = new SelectList(db.Users, "Id", "UserName");
ViewBag.DayId = new SelectList(db.MDays, "Id", "Name");

             return View();
        }

        // POST: /ClassRoutine/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(ClassRoutine ObjClassRoutine )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.ClassRoutines.Add(ObjClassRoutine);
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
        // GET: /ClassRoutine/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ClassRoutine ObjClassRoutine = db.ClassRoutines.Find(id);
            if (ObjClassRoutine == null)
            {
                return HttpNotFound();
            }
            ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjClassRoutine.ClassId);
ViewBag.SectionId = new SelectList(db.Sections, "Id", "SectionName", ObjClassRoutine.SectionId);
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName", ObjClassRoutine.SubjectId);
ViewBag.TeacherId = new SelectList(db.Users, "Id", "UserName", ObjClassRoutine.TeacherId);
ViewBag.DayId = new SelectList(db.MDays, "Id", "Name", ObjClassRoutine.DayId);

            return View(ObjClassRoutine);
        }

        // POST: /ClassRoutine/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(ClassRoutine ObjClassRoutine )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjClassRoutine).State = EntityState.Modified;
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
        // GET: /ClassRoutine/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ClassRoutine ObjClassRoutine = db.ClassRoutines.Find(id);
            if (ObjClassRoutine == null)
            {
                return HttpNotFound();
            }
            return View(ObjClassRoutine);
        }

        // POST: /ClassRoutine/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    ClassRoutine ObjClassRoutine = db.ClassRoutines.Find(id);
                    db.ClassRoutines.Remove(ObjClassRoutine);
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
        // GET: /ClassRoutine/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            ClassRoutine ObjClassRoutine = db.ClassRoutines.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjClassRoutine.ClassId);
ViewBag.SectionId = new SelectList(db.Sections, "Id", "SectionName", ObjClassRoutine.SectionId);
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName", ObjClassRoutine.SubjectId);
ViewBag.TeacherId = new SelectList(db.Users, "Id", "UserName", ObjClassRoutine.TeacherId);
ViewBag.DayId = new SelectList(db.MDays, "Id", "Name", ObjClassRoutine.DayId);

            }
            
            return View(ObjClassRoutine);
        }

        // POST: /ClassRoutine/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(ClassRoutine ObjClassRoutine )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjClassRoutine).State = EntityState.Modified;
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

