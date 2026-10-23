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
    public class LibraryBookController : BaseController
    { 
        // GET: /LibraryBook/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET LibraryBook/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.LibraryBooks.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.BookTitle), 
            Convert.ToString(c.BookId), 
            Convert.ToString(c.ISBNNo), 
            Convert.ToString(c.Edition), 
            Convert.ToString(c.Author), 
            Convert.ToString(c.Language), 
            Convert.ToString(c.Price), 
            Convert.ToString(c.Quantity), 
            Convert.ToString(c.AlmiraNo), 
            Convert.ToString(c.CoverPicture), 
            Convert.ToString(c.AddedBy), 
            Convert.ToString(c.DateAdded), 
            Convert.ToString(c.ModifiedBy), 
            Convert.ToString(c.DateModified), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /LibraryBook/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LibraryBook ObjLibraryBook = db.LibraryBooks.Find(id);
            if (ObjLibraryBook == null)
            {
                return HttpNotFound();
            }
            return View(ObjLibraryBook);
        }
        // GET: /LibraryBook/Create
        public ActionResult Create()
        {
             
             return View();
        }

        // POST: /LibraryBook/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(LibraryBook ObjLibraryBook ,HttpPostedFileBase CoverPicture,string HideImage1)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (CoverPicture != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(CoverPicture, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjLibraryBook.CoverPicture = fileName; 
                    } 
                    else 
                    { 
                        ObjLibraryBook.CoverPicture = HideImage1;  
                    }


                    db.LibraryBooks.Add(ObjLibraryBook);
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
        // GET: /LibraryBook/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LibraryBook ObjLibraryBook = db.LibraryBooks.Find(id);
            if (ObjLibraryBook == null)
            {
                return HttpNotFound();
            }
            
            return View(ObjLibraryBook);
        }

        // POST: /LibraryBook/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(LibraryBook ObjLibraryBook ,HttpPostedFileBase CoverPicture,string HideImage1)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (CoverPicture != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(CoverPicture, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjLibraryBook.CoverPicture = fileName; 
                    } 
                    else 
                    { 
                        ObjLibraryBook.CoverPicture = HideImage1;  
                    }


                    db.Entry(ObjLibraryBook).State = EntityState.Modified;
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
        // GET: /LibraryBook/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LibraryBook ObjLibraryBook = db.LibraryBooks.Find(id);
            if (ObjLibraryBook == null)
            {
                return HttpNotFound();
            }
            return View(ObjLibraryBook);
        }

        // POST: /LibraryBook/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    LibraryBook ObjLibraryBook = db.LibraryBooks.Find(id);
                    db.LibraryBooks.Remove(ObjLibraryBook);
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
        // GET: /LibraryBook/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            LibraryBook ObjLibraryBook = db.LibraryBooks.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                
            }
            
            return View(ObjLibraryBook);
        }

        // POST: /LibraryBook/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(LibraryBook ObjLibraryBook ,HttpPostedFileBase CoverPicture,string HideImage1)
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (CoverPicture != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(CoverPicture, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjLibraryBook.CoverPicture = fileName; 
                    } 
                    else 
                    { 
                        ObjLibraryBook.CoverPicture = HideImage1;  
                    }


                    db.Entry(ObjLibraryBook).State = EntityState.Modified;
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
         public ActionResult LibraryIssueAndReturnGetGrid(int id=0)
        {
            var tak = db.LibraryIssueAndReturns.Where(i=>i.LibraryBookId==id).ToArray();
             
            var result = from c in tak select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.LibraryBookId),
                Convert.ToString(c.LibraryMember_LibraryMemberId.LibraryId),Convert.ToString(c.IssueDate),
                Convert.ToString(c.DueDate),
                Convert.ToString(c.ReturnDate),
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

