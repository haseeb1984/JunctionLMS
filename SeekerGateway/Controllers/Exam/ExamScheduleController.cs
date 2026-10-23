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
    public class ExamScheduleController : BaseController
    { 
        // GET: /ExamSchedule/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET ExamSchedule/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.ExamSchedules.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.ExamTerm_ExamTermId.ExamTitle), 
            Convert.ToString(c.Classes_ClassId.ClassName), 
            Convert.ToString(c.Subject_SubjectId.SubjectName), 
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
        // GET: /ExamSchedule/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExamSchedule ObjExamSchedule = db.ExamSchedules.Find(id);
            if (ObjExamSchedule == null)
            {
                return HttpNotFound();
            }
            return View(ObjExamSchedule);
        }
        // GET: /ExamSchedule/Create
        public ActionResult Create()
        {
             ViewBag.ExamTermId = new SelectList(db.ExamTerms, "Id", "ExamTitle");
ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName");
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName");

             return View();
        }

        // POST: /ExamSchedule/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(ExamSchedule ObjExamSchedule )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.ExamSchedules.Add(ObjExamSchedule);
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
        // GET: /ExamSchedule/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExamSchedule ObjExamSchedule = db.ExamSchedules.Find(id);
            if (ObjExamSchedule == null)
            {
                return HttpNotFound();
            }
            ViewBag.ExamTermId = new SelectList(db.ExamTerms, "Id", "ExamTitle", ObjExamSchedule.ExamTermId);
ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjExamSchedule.ClassId);
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName", ObjExamSchedule.SubjectId);

            return View(ObjExamSchedule);
        }

        // POST: /ExamSchedule/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(ExamSchedule ObjExamSchedule )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjExamSchedule).State = EntityState.Modified;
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
        // GET: /ExamSchedule/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExamSchedule ObjExamSchedule = db.ExamSchedules.Find(id);
            if (ObjExamSchedule == null)
            {
                return HttpNotFound();
            }
            return View(ObjExamSchedule);
        }

        // POST: /ExamSchedule/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    ExamSchedule ObjExamSchedule = db.ExamSchedules.Find(id);
                    db.ExamSchedules.Remove(ObjExamSchedule);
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
        // GET: /ExamSchedule/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            ExamSchedule ObjExamSchedule = db.ExamSchedules.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.ExamTermId = new SelectList(db.ExamTerms, "Id", "ExamTitle", ObjExamSchedule.ExamTermId);
ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjExamSchedule.ClassId);
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName", ObjExamSchedule.SubjectId);

            }
            
            return View(ObjExamSchedule);
        }

        // POST: /ExamSchedule/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(ExamSchedule ObjExamSchedule )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjExamSchedule).State = EntityState.Modified;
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

