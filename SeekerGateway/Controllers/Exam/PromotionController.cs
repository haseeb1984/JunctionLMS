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
    public class PromotionController : BaseController
    { 
        // GET: /Promotion/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET Promotion/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.Promotions.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.Student_StudentId.FullName), 
            Convert.ToString(c.SessionYear_RunningSessionId.Name), 
            Convert.ToString(c.SessionYear_PromoteToSessionId.Name), 
            Convert.ToString(c.Classes_CurrentClassId.ClassName), 
            Convert.ToString(c.Classes_PromoteToClassId.ClassName), 
            Convert.ToString(c.Section_PromoteToSectionId.SectionName), 
            Convert.ToString(c.ExamMark_ExamMarkId.Remark), 
            Convert.ToString(c.NextRollNumber), 
            Convert.ToString(c.AddedBy), 
            Convert.ToString(c.DateAdded), 
            Convert.ToString(c.ModifiedBy), 
            Convert.ToString(c.DateModified), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /Promotion/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Promotion ObjPromotion = db.Promotions.Find(id);
            if (ObjPromotion == null)
            {
                return HttpNotFound();
            }
            return View(ObjPromotion);
        }
        // GET: /Promotion/Create
        public ActionResult Create()
        {
             ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName");
ViewBag.RunningSessionId = new SelectList(db.SessionYears, "Id", "Name");
ViewBag.PromoteToSessionId = new SelectList(db.SessionYears, "Id", "Name");
ViewBag.CurrentClassId = new SelectList(db.Classess, "Id", "ClassName");
ViewBag.PromoteToClassId = new SelectList(db.Classess, "Id", "ClassName");
ViewBag.PromoteToSectionId = new SelectList(db.Sections, "Id", "SectionName");
ViewBag.ExamMarkId = new SelectList(db.ExamMarks, "Id", "Remark");

             return View();
        }

        // POST: /Promotion/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(Promotion ObjPromotion )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Promotions.Add(ObjPromotion);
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
        // GET: /Promotion/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Promotion ObjPromotion = db.Promotions.Find(id);
            if (ObjPromotion == null)
            {
                return HttpNotFound();
            }
            ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName", ObjPromotion.StudentId);
ViewBag.RunningSessionId = new SelectList(db.SessionYears, "Id", "Name", ObjPromotion.RunningSessionId);
ViewBag.PromoteToSessionId = new SelectList(db.SessionYears, "Id", "Name", ObjPromotion.PromoteToSessionId);
ViewBag.CurrentClassId = new SelectList(db.Classess, "Id", "ClassName", ObjPromotion.CurrentClassId);
ViewBag.PromoteToClassId = new SelectList(db.Classess, "Id", "ClassName", ObjPromotion.PromoteToClassId);
ViewBag.PromoteToSectionId = new SelectList(db.Sections, "Id", "SectionName", ObjPromotion.PromoteToSectionId);
ViewBag.ExamMarkId = new SelectList(db.ExamMarks, "Id", "Remark", ObjPromotion.ExamMarkId);

            return View(ObjPromotion);
        }

        // POST: /Promotion/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(Promotion ObjPromotion )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjPromotion).State = EntityState.Modified;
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
        // GET: /Promotion/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Promotion ObjPromotion = db.Promotions.Find(id);
            if (ObjPromotion == null)
            {
                return HttpNotFound();
            }
            return View(ObjPromotion);
        }

        // POST: /Promotion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    Promotion ObjPromotion = db.Promotions.Find(id);
                    db.Promotions.Remove(ObjPromotion);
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
        // GET: /Promotion/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            Promotion ObjPromotion = db.Promotions.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName", ObjPromotion.StudentId);
ViewBag.RunningSessionId = new SelectList(db.SessionYears, "Id", "Name", ObjPromotion.RunningSessionId);
ViewBag.PromoteToSessionId = new SelectList(db.SessionYears, "Id", "Name", ObjPromotion.PromoteToSessionId);
ViewBag.CurrentClassId = new SelectList(db.Classess, "Id", "ClassName", ObjPromotion.CurrentClassId);
ViewBag.PromoteToClassId = new SelectList(db.Classess, "Id", "ClassName", ObjPromotion.PromoteToClassId);
ViewBag.PromoteToSectionId = new SelectList(db.Sections, "Id", "SectionName", ObjPromotion.PromoteToSectionId);
ViewBag.ExamMarkId = new SelectList(db.ExamMarks, "Id", "Remark", ObjPromotion.ExamMarkId);

            }
            
            return View(ObjPromotion);
        }

        // POST: /Promotion/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(Promotion ObjPromotion )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjPromotion).State = EntityState.Modified;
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

