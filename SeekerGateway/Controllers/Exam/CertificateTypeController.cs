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
    public class CertificateTypeController : BaseController
    { 
        // GET: /CertificateType/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET CertificateType/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.CertificateTypes.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.CertificateName), 
            Convert.ToString(c.SchoolName), 
            Convert.ToString(c.CertificateText), 
            Convert.ToString(c.FooterLeftText), 
            Convert.ToString(c.FooterMiddleText), 
            Convert.ToString(c.FooterRightText), 
            Convert.ToString(c.Background), 
            Convert.ToString(c.DateCreated), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /CertificateType/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CertificateType ObjCertificateType = db.CertificateTypes.Find(id);
            if (ObjCertificateType == null)
            {
                return HttpNotFound();
            }
            return View(ObjCertificateType);
        }
        // GET: /CertificateType/Create
        public ActionResult Create()
        {
             
             return View();
        }

        // POST: /CertificateType/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(CertificateType ObjCertificateType ,HttpPostedFileBase Background,string HideImage1)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (Background != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(Background, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjCertificateType.Background = fileName; 
                    } 
                    else 
                    { 
                        ObjCertificateType.Background = HideImage1;  
                    }


                    db.CertificateTypes.Add(ObjCertificateType);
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
        // GET: /CertificateType/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CertificateType ObjCertificateType = db.CertificateTypes.Find(id);
            if (ObjCertificateType == null)
            {
                return HttpNotFound();
            }
            
            return View(ObjCertificateType);
        }

        // POST: /CertificateType/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(CertificateType ObjCertificateType ,HttpPostedFileBase Background,string HideImage1)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (Background != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(Background, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjCertificateType.Background = fileName; 
                    } 
                    else 
                    { 
                        ObjCertificateType.Background = HideImage1;  
                    }


                    db.Entry(ObjCertificateType).State = EntityState.Modified;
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
        // GET: /CertificateType/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CertificateType ObjCertificateType = db.CertificateTypes.Find(id);
            if (ObjCertificateType == null)
            {
                return HttpNotFound();
            }
            return View(ObjCertificateType);
        }

        // POST: /CertificateType/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    CertificateType ObjCertificateType = db.CertificateTypes.Find(id);
                    db.CertificateTypes.Remove(ObjCertificateType);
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
        // GET: /CertificateType/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            CertificateType ObjCertificateType = db.CertificateTypes.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                
            }
            
            return View(ObjCertificateType);
        }

        // POST: /CertificateType/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(CertificateType ObjCertificateType ,HttpPostedFileBase Background,string HideImage1)
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (Background != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(Background, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjCertificateType.Background = fileName; 
                    } 
                    else 
                    { 
                        ObjCertificateType.Background = HideImage1;  
                    }


                    db.Entry(ObjCertificateType).State = EntityState.Modified;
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

