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
    public class SyllabusController : BaseController
    { 
        // GET: /Syllabus/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET Syllabus/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.Syllabuss.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.Title), 
            Convert.ToString(c.Classes_ClassId.ClassName), 
            Convert.ToString(c.Subject_SubjectId.SubjectName), 
            Convert.ToString(c.SyllabusFile), 
            Convert.ToString(c.ExtraNote), 
            Convert.ToString(c.SessionYear_RunningYearId.Name), 
            Convert.ToString(c.AddedBy), 
            Convert.ToString(c.DateAdded), 
            Convert.ToString(c.ModifiedBy), 
            Convert.ToString(c.DateModified), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /Syllabus/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Syllabus ObjSyllabus = db.Syllabuss.Find(id);
            if (ObjSyllabus == null)
            {
                return HttpNotFound();
            }
            return View(ObjSyllabus);
        }
        // GET: /Syllabus/Create
        public ActionResult Create()
        {
             ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName");
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName");
ViewBag.RunningYearId = new SelectList(db.SessionYears, "Id", "Name");

             return View();
        }

        // POST: /Syllabus/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(Syllabus ObjSyllabus ,HttpPostedFileBase SyllabusFile,string HideImage1)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (SyllabusFile != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(SyllabusFile, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjSyllabus.SyllabusFile = fileName; 
                    } 
                    else 
                    { 
                        ObjSyllabus.SyllabusFile = HideImage1;  
                    }


                    db.Syllabuss.Add(ObjSyllabus);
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
        // GET: /Syllabus/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Syllabus ObjSyllabus = db.Syllabuss.Find(id);
            if (ObjSyllabus == null)
            {
                return HttpNotFound();
            }
            ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjSyllabus.ClassId);
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName", ObjSyllabus.SubjectId);
ViewBag.RunningYearId = new SelectList(db.SessionYears, "Id", "Name", ObjSyllabus.RunningYearId);

            return View(ObjSyllabus);
        }

        // POST: /Syllabus/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(Syllabus ObjSyllabus ,HttpPostedFileBase SyllabusFile,string HideImage1)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (SyllabusFile != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(SyllabusFile, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjSyllabus.SyllabusFile = fileName; 
                    } 
                    else 
                    { 
                        ObjSyllabus.SyllabusFile = HideImage1;  
                    }


                    db.Entry(ObjSyllabus).State = EntityState.Modified;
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
        // GET: /Syllabus/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Syllabus ObjSyllabus = db.Syllabuss.Find(id);
            if (ObjSyllabus == null)
            {
                return HttpNotFound();
            }
            return View(ObjSyllabus);
        }

        // POST: /Syllabus/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    Syllabus ObjSyllabus = db.Syllabuss.Find(id);
                    db.Syllabuss.Remove(ObjSyllabus);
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
        // GET: /Syllabus/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            Syllabus ObjSyllabus = db.Syllabuss.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjSyllabus.ClassId);
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName", ObjSyllabus.SubjectId);
ViewBag.RunningYearId = new SelectList(db.SessionYears, "Id", "Name", ObjSyllabus.RunningYearId);

            }
            
            return View(ObjSyllabus);
        }

        // POST: /Syllabus/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(Syllabus ObjSyllabus ,HttpPostedFileBase SyllabusFile,string HideImage1)
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (SyllabusFile != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(SyllabusFile, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjSyllabus.SyllabusFile = fileName; 
                    } 
                    else 
                    { 
                        ObjSyllabus.SyllabusFile = HideImage1;  
                    }


                    db.Entry(ObjSyllabus).State = EntityState.Modified;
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

