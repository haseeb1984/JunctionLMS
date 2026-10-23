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
    public class ExamSuggestionController : BaseController
    { 
        // GET: /ExamSuggestion/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET ExamSuggestion/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.ExamSuggestions.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.SuggestionTitle), 
            Convert.ToString(c.ExamTerm_ExamTermId.ExamTitle), 
            Convert.ToString(c.Classes_ClassId.ClassName), 
            Convert.ToString(c.Subject_SubjectId.SubjectName), 
            Convert.ToString(c.Suggestion), 
            Convert.ToString(c.Note), 
            Convert.ToString(c.AddedBy), 
            Convert.ToString(c.DateAdded), 
            Convert.ToString(c.ModifiedBy), 
            Convert.ToString(c.DateModified), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /ExamSuggestion/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExamSuggestion ObjExamSuggestion = db.ExamSuggestions.Find(id);
            if (ObjExamSuggestion == null)
            {
                return HttpNotFound();
            }
            return View(ObjExamSuggestion);
        }
        // GET: /ExamSuggestion/Create
        public ActionResult Create()
        {
             ViewBag.ExamTermId = new SelectList(db.ExamTerms, "Id", "ExamTitle");
ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName");
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName");

             return View();
        }

        // POST: /ExamSuggestion/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(ExamSuggestion ObjExamSuggestion ,HttpPostedFileBase Suggestion,string HideImage1)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (Suggestion != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(Suggestion, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjExamSuggestion.Suggestion = fileName; 
                    } 
                    else 
                    { 
                        ObjExamSuggestion.Suggestion = HideImage1;  
                    }


                    db.ExamSuggestions.Add(ObjExamSuggestion);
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
        // GET: /ExamSuggestion/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExamSuggestion ObjExamSuggestion = db.ExamSuggestions.Find(id);
            if (ObjExamSuggestion == null)
            {
                return HttpNotFound();
            }
            ViewBag.ExamTermId = new SelectList(db.ExamTerms, "Id", "ExamTitle", ObjExamSuggestion.ExamTermId);
ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjExamSuggestion.ClassId);
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName", ObjExamSuggestion.SubjectId);

            return View(ObjExamSuggestion);
        }

        // POST: /ExamSuggestion/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(ExamSuggestion ObjExamSuggestion ,HttpPostedFileBase Suggestion,string HideImage1)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (Suggestion != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(Suggestion, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjExamSuggestion.Suggestion = fileName; 
                    } 
                    else 
                    { 
                        ObjExamSuggestion.Suggestion = HideImage1;  
                    }


                    db.Entry(ObjExamSuggestion).State = EntityState.Modified;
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
        // GET: /ExamSuggestion/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ExamSuggestion ObjExamSuggestion = db.ExamSuggestions.Find(id);
            if (ObjExamSuggestion == null)
            {
                return HttpNotFound();
            }
            return View(ObjExamSuggestion);
        }

        // POST: /ExamSuggestion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    ExamSuggestion ObjExamSuggestion = db.ExamSuggestions.Find(id);
                    db.ExamSuggestions.Remove(ObjExamSuggestion);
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
        // GET: /ExamSuggestion/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            ExamSuggestion ObjExamSuggestion = db.ExamSuggestions.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.ExamTermId = new SelectList(db.ExamTerms, "Id", "ExamTitle", ObjExamSuggestion.ExamTermId);
ViewBag.ClassId = new SelectList(db.Classess, "Id", "ClassName", ObjExamSuggestion.ClassId);
ViewBag.SubjectId = new SelectList(db.Subjects, "Id", "SubjectName", ObjExamSuggestion.SubjectId);

            }
            
            return View(ObjExamSuggestion);
        }

        // POST: /ExamSuggestion/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(ExamSuggestion ObjExamSuggestion ,HttpPostedFileBase Suggestion,string HideImage1)
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (Suggestion != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(Suggestion, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjExamSuggestion.Suggestion = fileName; 
                    } 
                    else 
                    { 
                        ObjExamSuggestion.Suggestion = HideImage1;  
                    }


                    db.Entry(ObjExamSuggestion).State = EntityState.Modified;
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

