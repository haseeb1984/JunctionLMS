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
    public class MyDocumentController : BaseController
    {
        // GET: /MyDocument/
        public ActionResult Index()
        {
            return View();
        }

        // GET MyDocument/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.MyDocuments.ToArray();

            var result = from c in tak
                         select new string[] { c.Id.ToString(), Convert.ToString(c.Id),
            Convert.ToString(c.User_UserId !=null?c.User_UserId.UserName:""),
            Convert.ToString(c.Student_StudentId !=null?c.Student_StudentId.FullName:""),
            Convert.ToString(c.Title),
            Convert.ToString(c.FileName),
            Convert.ToString(c.FileExtension),
            Convert.ToString(c.FileSize),
            Convert.ToString(c.AddedBy),
            Convert.ToString(c.DateAdded),
            Convert.ToString(c.ModifiedBy),
            Convert.ToString(c.DateModified),
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /MyDocument/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MyDocument ObjMyDocument = db.MyDocuments.Find(id);
            if (ObjMyDocument == null)
            {
                return HttpNotFound();
            }
            return View(ObjMyDocument);
        }
        // GET: /MyDocument/Create
        public ActionResult Create()
        {
            ViewBag.UserId = new SelectList(db.Users, "Id", "UserName");
            ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName");

            return View();
        }

        // POST: /MyDocument/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(MyDocument ObjMyDocument, HttpPostedFileBase FileName, string HideImage1)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (ModelState.IsValid)
                {
                    if (FileName != null)
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(FileName, Server.MapPath("~/Uploads"));
                        ModelState.Clear();
                        ObjMyDocument.FileName = fileName;

                    }
                    else
                    {
                        ObjMyDocument.FileName = HideImage1;
                    }

                    
                    db.MyDocuments.Add(ObjMyDocument);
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
        // GET: /MyDocument/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MyDocument ObjMyDocument = db.MyDocuments.Find(id);
            if (ObjMyDocument == null)
            {
                return HttpNotFound();
            }
            ViewBag.UserId = new SelectList(db.Users, "Id", "UserName", ObjMyDocument.UserId);
            ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName", ObjMyDocument.StudentId);

            return View(ObjMyDocument);
        }

        // POST: /MyDocument/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(MyDocument ObjMyDocument, HttpPostedFileBase FileName, string HideImage1)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (ModelState.IsValid)
                {
                    if (FileName != null)
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(FileName, Server.MapPath("~/Uploads"));
                        ModelState.Clear();
                        ObjMyDocument.FileName = fileName;
                    }
                    else
                    {
                        ObjMyDocument.FileName = HideImage1;
                    }


                    db.Entry(ObjMyDocument).State = EntityState.Modified;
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
        // GET: /MyDocument/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MyDocument ObjMyDocument = db.MyDocuments.Find(id);
            if (ObjMyDocument == null)
            {
                return HttpNotFound();
            }
            return View(ObjMyDocument);
        }

        // POST: /MyDocument/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {

                MyDocument ObjMyDocument = db.MyDocuments.Find(id);
                db.MyDocuments.Remove(ObjMyDocument);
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
        // GET: /MyDocument/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        {
            MyDocument ObjMyDocument = db.MyDocuments.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.UserId = new SelectList(db.Users, "Id", "UserName", ObjMyDocument.UserId);
                ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName", ObjMyDocument.StudentId);

            }

            return View(ObjMyDocument);
        }

        // POST: /MyDocument/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(MyDocument ObjMyDocument, HttpPostedFileBase FileName, string HideImage1)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (ModelState.IsValid)
                {
                    if (FileName != null)
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(FileName, Server.MapPath("~/Uploads"));
                        ModelState.Clear();
                        ObjMyDocument.FileName = fileName;
                    }
                    else
                    {
                        ObjMyDocument.FileName = HideImage1;
                    }


                    db.Entry(ObjMyDocument).State = EntityState.Modified;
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

