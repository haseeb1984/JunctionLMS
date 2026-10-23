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
    public class TransportMemberController : BaseController
    { 
        // GET: /TransportMember/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET TransportMember/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.TransportMembers.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.TransportRoute_TransportRouteId.TransportRouteTitle), 
            Convert.ToString(c.User_UserId !=null?c.User_UserId.UserName:""), 
            Convert.ToString(c.Student_StudentId !=null?c.Student_StudentId.FullName:""), 
            Convert.ToString(c.AddedBy), 
            Convert.ToString(c.DateAdded), 
            Convert.ToString(c.ModifiedBy), 
            Convert.ToString(c.DateModified), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /TransportMember/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TransportMember ObjTransportMember = db.TransportMembers.Find(id);
            if (ObjTransportMember == null)
            {
                return HttpNotFound();
            }
            return View(ObjTransportMember);
        }
        // GET: /TransportMember/Create
        public ActionResult Create()
        {
             ViewBag.TransportRouteId = new SelectList(db.TransportRoutes, "Id", "TransportRouteTitle");
ViewBag.UserId = new SelectList(db.Users, "Id", "UserName");
ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName");

             return View();
        }

        // POST: /TransportMember/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(TransportMember ObjTransportMember )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.TransportMembers.Add(ObjTransportMember);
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
        // GET: /TransportMember/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TransportMember ObjTransportMember = db.TransportMembers.Find(id);
            if (ObjTransportMember == null)
            {
                return HttpNotFound();
            }
            ViewBag.TransportRouteId = new SelectList(db.TransportRoutes, "Id", "TransportRouteTitle", ObjTransportMember.TransportRouteId);
ViewBag.UserId = new SelectList(db.Users, "Id", "UserName", ObjTransportMember.UserId);
ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName", ObjTransportMember.StudentId);

            return View(ObjTransportMember);
        }

        // POST: /TransportMember/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(TransportMember ObjTransportMember )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjTransportMember).State = EntityState.Modified;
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
        // GET: /TransportMember/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TransportMember ObjTransportMember = db.TransportMembers.Find(id);
            if (ObjTransportMember == null)
            {
                return HttpNotFound();
            }
            return View(ObjTransportMember);
        }

        // POST: /TransportMember/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    TransportMember ObjTransportMember = db.TransportMembers.Find(id);
                    db.TransportMembers.Remove(ObjTransportMember);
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
        // GET: /TransportMember/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            TransportMember ObjTransportMember = db.TransportMembers.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.TransportRouteId = new SelectList(db.TransportRoutes, "Id", "TransportRouteTitle", ObjTransportMember.TransportRouteId);
ViewBag.UserId = new SelectList(db.Users, "Id", "UserName", ObjTransportMember.UserId);
ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName", ObjTransportMember.StudentId);

            }
            
            return View(ObjTransportMember);
        }

        // POST: /TransportMember/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(TransportMember ObjTransportMember )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjTransportMember).State = EntityState.Modified;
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

