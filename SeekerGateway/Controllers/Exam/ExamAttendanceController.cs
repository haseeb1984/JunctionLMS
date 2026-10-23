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
    public class ExamAttendanceController : BaseController
    { 
        // GET: /ExamAttendance/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET ExamAttendance/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.ExamAttendances.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.Student_StudentId.FullName), 
            Convert.ToString(c.ExamTerm_ExamTermId.ExamTitle), 
            Convert.ToString(c.Subject_SubjectId.SubjectName), 
            Convert.ToString(c.IsPresent), 
            Convert.ToString(c.AddedBy), 
            Convert.ToString(c.DateAdded), 
            Convert.ToString(c.ModifiedBy), 
            Convert.ToString(c.DateModified), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /ExamAttendance/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExamAttendance ObjExamAttendance = db.ExamAttendances.Find(id);
            if (ObjExamAttendance == null)
            {
                return HttpNotFound();
            }
            return View(ObjExamAttendance);
        }
        // GET: /ExamAttendance/Create
        public ActionResult Create()
        {
             ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName");
ViewBag.ExamTermId = new SelectList(db.ExamTerms, "Id", "ExamTitle");
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName");

             return View();
        }

        // POST: /ExamAttendance/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(ExamAttendance ObjExamAttendance )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.ExamAttendances.Add(ObjExamAttendance);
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
        // GET: /ExamAttendance/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExamAttendance ObjExamAttendance = db.ExamAttendances.Find(id);
            if (ObjExamAttendance == null)
            {
                return HttpNotFound();
            }
            ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName", ObjExamAttendance.StudentId);
ViewBag.ExamTermId = new SelectList(db.ExamTerms, "Id", "ExamTitle", ObjExamAttendance.ExamTermId);
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName", ObjExamAttendance.SubjectId);

            return View(ObjExamAttendance);
        }

        // POST: /ExamAttendance/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(ExamAttendance ObjExamAttendance )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjExamAttendance).State = EntityState.Modified;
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
        // GET: /ExamAttendance/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExamAttendance ObjExamAttendance = db.ExamAttendances.Find(id);
            if (ObjExamAttendance == null)
            {
                return HttpNotFound();
            }
            return View(ObjExamAttendance);
        }

        // POST: /ExamAttendance/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    ExamAttendance ObjExamAttendance = db.ExamAttendances.Find(id);
                    db.ExamAttendances.Remove(ObjExamAttendance);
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
        // GET: /ExamAttendance/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            ExamAttendance ObjExamAttendance = db.ExamAttendances.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName", ObjExamAttendance.StudentId);
ViewBag.ExamTermId = new SelectList(db.ExamTerms, "Id", "ExamTitle", ObjExamAttendance.ExamTermId);
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName", ObjExamAttendance.SubjectId);

            }
            
            return View(ObjExamAttendance);
        }

        // POST: /ExamAttendance/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(ExamAttendance ObjExamAttendance )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjExamAttendance).State = EntityState.Modified;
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

