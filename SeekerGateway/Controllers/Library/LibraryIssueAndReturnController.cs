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
    public class LibraryIssueAndReturnController : BaseController
    { 
        // GET: /LibraryIssueAndReturn/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET LibraryIssueAndReturn/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.LibraryIssueAndReturns.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.LibraryBook_LibraryBookId.BookTitle), 
            Convert.ToString(c.LibraryMember_LibraryMemberId.LibraryId), 
            Convert.ToString(c.IssueDate), 
            Convert.ToString(c.DueDate), 
            Convert.ToString(c.ReturnDate), 
            Convert.ToString(c.AddedBy), 
            Convert.ToString(c.DateAdded), 
            Convert.ToString(c.ModifiedBy), 
            Convert.ToString(c.DateModified), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /LibraryIssueAndReturn/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LibraryIssueAndReturn ObjLibraryIssueAndReturn = db.LibraryIssueAndReturns.Find(id);
            if (ObjLibraryIssueAndReturn == null)
            {
                return HttpNotFound();
            }
            return View(ObjLibraryIssueAndReturn);
        }
        // GET: /LibraryIssueAndReturn/Create
        public ActionResult Create()
        {
             ViewBag.LibraryBookId = new SelectList(db.LibraryBooks, "Id", "BookTitle");
ViewBag.LibraryMemberId = new SelectList(db.LibraryMembers, "Id", "LibraryId");

             return View();
        }

        // POST: /LibraryIssueAndReturn/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(LibraryIssueAndReturn ObjLibraryIssueAndReturn )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.LibraryIssueAndReturns.Add(ObjLibraryIssueAndReturn);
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
        // GET: /LibraryIssueAndReturn/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LibraryIssueAndReturn ObjLibraryIssueAndReturn = db.LibraryIssueAndReturns.Find(id);
            if (ObjLibraryIssueAndReturn == null)
            {
                return HttpNotFound();
            }
            ViewBag.LibraryBookId = new SelectList(db.LibraryBooks, "Id", "BookTitle", ObjLibraryIssueAndReturn.LibraryBookId);
ViewBag.LibraryMemberId = new SelectList(db.LibraryMembers, "Id", "LibraryId", ObjLibraryIssueAndReturn.LibraryMemberId);

            return View(ObjLibraryIssueAndReturn);
        }

        // POST: /LibraryIssueAndReturn/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(LibraryIssueAndReturn ObjLibraryIssueAndReturn )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjLibraryIssueAndReturn).State = EntityState.Modified;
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
        // GET: /LibraryIssueAndReturn/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LibraryIssueAndReturn ObjLibraryIssueAndReturn = db.LibraryIssueAndReturns.Find(id);
            if (ObjLibraryIssueAndReturn == null)
            {
                return HttpNotFound();
            }
            return View(ObjLibraryIssueAndReturn);
        }

        // POST: /LibraryIssueAndReturn/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    LibraryIssueAndReturn ObjLibraryIssueAndReturn = db.LibraryIssueAndReturns.Find(id);
                    db.LibraryIssueAndReturns.Remove(ObjLibraryIssueAndReturn);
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
        // GET: /LibraryIssueAndReturn/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            LibraryIssueAndReturn ObjLibraryIssueAndReturn = db.LibraryIssueAndReturns.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.LibraryBookId = new SelectList(db.LibraryBooks, "Id", "BookTitle", ObjLibraryIssueAndReturn.LibraryBookId);
ViewBag.LibraryMemberId = new SelectList(db.LibraryMembers, "Id", "LibraryId", ObjLibraryIssueAndReturn.LibraryMemberId);

            }
            
            return View(ObjLibraryIssueAndReturn);
        }

        // POST: /LibraryIssueAndReturn/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(LibraryIssueAndReturn ObjLibraryIssueAndReturn )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjLibraryIssueAndReturn).State = EntityState.Modified;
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

