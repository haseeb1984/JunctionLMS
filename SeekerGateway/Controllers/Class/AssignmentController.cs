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
    public class AssignmentController : BaseController
    { 
        // GET: /Assignment/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET Assignment/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.Assignments.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.AssignmentTitle), 
            Convert.ToString(c.Classes_ClassId.ClassName), 
            Convert.ToString(c.Subject_SubjectId.SubjectName), 
            Convert.ToString(c.Deadline), 
            Convert.ToString(c.AssignmentFile), 
            Convert.ToString(c.Note), 
            Convert.ToString(c.SessionYear_RunningYearId.Name), 
            Convert.ToString(c.AddedBy), 
            Convert.ToString(c.DateAdded), 
            Convert.ToString(c.ModifiedBy), 
            Convert.ToString(c.DateModified), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /Assignment/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Assignment ObjAssignment = db.Assignments.Find(id);
            if (ObjAssignment == null)
            {
                return HttpNotFound();
            }
            return View(ObjAssignment);
        }
        // GET: /Assignment/Create
        public ActionResult Create()
        {
             ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName");
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName");
ViewBag.RunningYearId = new SelectList(db.SessionYears, "Id", "Name");

             return View();
        }

        // POST: /Assignment/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(Assignment ObjAssignment ,HttpPostedFileBase AssignmentFile,string HideImage1)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (AssignmentFile != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(AssignmentFile, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjAssignment.AssignmentFile = fileName; 
                    } 
                    else 
                    { 
                        ObjAssignment.AssignmentFile = HideImage1;  
                    }


                    db.Assignments.Add(ObjAssignment);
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
        // GET: /Assignment/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Assignment ObjAssignment = db.Assignments.Find(id);
            if (ObjAssignment == null)
            {
                return HttpNotFound();
            }
            ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjAssignment.ClassId);
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName", ObjAssignment.SubjectId);
ViewBag.RunningYearId = new SelectList(db.SessionYears, "Id", "Name", ObjAssignment.RunningYearId);

            return View(ObjAssignment);
        }

        // POST: /Assignment/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(Assignment ObjAssignment ,HttpPostedFileBase AssignmentFile,string HideImage1)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (AssignmentFile != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(AssignmentFile, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjAssignment.AssignmentFile = fileName; 
                    } 
                    else 
                    { 
                        ObjAssignment.AssignmentFile = HideImage1;  
                    }


                    db.Entry(ObjAssignment).State = EntityState.Modified;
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
        // GET: /Assignment/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Assignment ObjAssignment = db.Assignments.Find(id);
            if (ObjAssignment == null)
            {
                return HttpNotFound();
            }
            return View(ObjAssignment);
        }

        // POST: /Assignment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    Assignment ObjAssignment = db.Assignments.Find(id);
                    db.Assignments.Remove(ObjAssignment);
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
        // GET: /Assignment/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            Assignment ObjAssignment = db.Assignments.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjAssignment.ClassId);
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName", ObjAssignment.SubjectId);
ViewBag.RunningYearId = new SelectList(db.SessionYears, "Id", "Name", ObjAssignment.RunningYearId);

            }
            
            return View(ObjAssignment);
        }

        // POST: /Assignment/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(Assignment ObjAssignment ,HttpPostedFileBase AssignmentFile,string HideImage1)
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (AssignmentFile != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(AssignmentFile, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjAssignment.AssignmentFile = fileName; 
                    } 
                    else 
                    { 
                        ObjAssignment.AssignmentFile = HideImage1;  
                    }


                    db.Entry(ObjAssignment).State = EntityState.Modified;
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

