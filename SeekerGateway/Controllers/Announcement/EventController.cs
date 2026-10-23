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
    public class EventController : BaseController
    { 
        // GET: /Event/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET Event/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.Events.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.EventTitle), 
            Convert.ToString(c.Role_EventForRoleId.RoleName), 
            Convert.ToString(c.EventPlace), 
            Convert.ToString(c.FromDate), 
            Convert.ToString(c.ToDate), 
            Convert.ToString(c.EventImage), 
            Convert.ToString(c.Details), 
            Convert.ToString(c.AddedBy), 
            Convert.ToString(c.DateAdded), 
            Convert.ToString(c.ModifiedBy), 
            Convert.ToString(c.DateModified), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /Event/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Event ObjEvent = db.Events.Find(id);
            if (ObjEvent == null)
            {
                return HttpNotFound();
            }
            return View(ObjEvent);
        }
        // GET: /Event/Create
        public ActionResult Create()
        {
             ViewBag.EventForRoleId = new SelectList(db.Roles, "Id", "RoleName");

             return View();
        }

        // POST: /Event/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(Event ObjEvent ,HttpPostedFileBase EventImage,string HideImage1)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (EventImage != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(EventImage, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjEvent.EventImage = fileName; 
                    } 
                    else 
                    { 
                        ObjEvent.EventImage = HideImage1;  
                    }


                    db.Events.Add(ObjEvent);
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
        // GET: /Event/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Event ObjEvent = db.Events.Find(id);
            if (ObjEvent == null)
            {
                return HttpNotFound();
            }
            ViewBag.EventForRoleId = new SelectList(db.Roles, "Id", "RoleName", ObjEvent.EventForRoleId);

            return View(ObjEvent);
        }

        // POST: /Event/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(Event ObjEvent ,HttpPostedFileBase EventImage,string HideImage1)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (EventImage != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(EventImage, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjEvent.EventImage = fileName; 
                    } 
                    else 
                    { 
                        ObjEvent.EventImage = HideImage1;  
                    }


                    db.Entry(ObjEvent).State = EntityState.Modified;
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
        // GET: /Event/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Event ObjEvent = db.Events.Find(id);
            if (ObjEvent == null)
            {
                return HttpNotFound();
            }
            return View(ObjEvent);
        }

        // POST: /Event/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    Event ObjEvent = db.Events.Find(id);
                    db.Events.Remove(ObjEvent);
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
        // GET: /Event/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            Event ObjEvent = db.Events.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.EventForRoleId = new SelectList(db.Roles, "Id", "RoleName", ObjEvent.EventForRoleId);

            }
            
            return View(ObjEvent);
        }

        // POST: /Event/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(Event ObjEvent ,HttpPostedFileBase EventImage,string HideImage1)
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    if (EventImage != null) 
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(EventImage, Server.MapPath("~/Uploads"));
                        ModelState.Clear(); 
                        ObjEvent.EventImage = fileName; 
                    } 
                    else 
                    { 
                        ObjEvent.EventImage = HideImage1;  
                    }


                    db.Entry(ObjEvent).State = EntityState.Modified;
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

