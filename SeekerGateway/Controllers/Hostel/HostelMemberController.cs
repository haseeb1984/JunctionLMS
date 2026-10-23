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
    public class HostelMemberController : BaseController
    { 
        // GET: /HostelMember/
        public ActionResult Index()
        {
            return View();
        }
        
        // GET HostelMember/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.HostelMembers.ToArray();
             
            var result = from c in tak select new string[] { c.Id.ToString(), Convert.ToString(c.Id), 
            Convert.ToString(c.HostelRoom_HostelRoomId.RoomNo), 
            Convert.ToString(c.User_UserId !=null?c.User_UserId.UserName:""), 
            Convert.ToString(c.Student_StudentId !=null?c.Student_StudentId.FullName:""), 
            Convert.ToString(c.AddedBy), 
            Convert.ToString(c.DateAdded), 
            Convert.ToString(c.ModifiedBy), 
            Convert.ToString(c.DateModified), 
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /HostelMember/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            HostelMember ObjHostelMember = db.HostelMembers.Find(id);
            if (ObjHostelMember == null)
            {
                return HttpNotFound();
            }
            return View(ObjHostelMember);
        }
        // GET: /HostelMember/Create
        public ActionResult Create()
        {
             ViewBag.HostelRoomId = new SelectList(db.HostelRooms, "Id", "RoomNo");
ViewBag.UserId = new SelectList(db.Users, "Id", "UserName");
ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName");

             return View();
        }

        // POST: /HostelMember/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(HostelMember ObjHostelMember )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.HostelMembers.Add(ObjHostelMember);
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
        // GET: /HostelMember/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            HostelMember ObjHostelMember = db.HostelMembers.Find(id);
            if (ObjHostelMember == null)
            {
                return HttpNotFound();
            }
            ViewBag.HostelRoomId = new SelectList(db.HostelRooms, "Id", "RoomNo", ObjHostelMember.HostelRoomId);
ViewBag.UserId = new SelectList(db.Users, "Id", "UserName", ObjHostelMember.UserId);
ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName", ObjHostelMember.StudentId);

            return View(ObjHostelMember);
        }

        // POST: /HostelMember/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(HostelMember ObjHostelMember )
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjHostelMember).State = EntityState.Modified;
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
        // GET: /HostelMember/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            HostelMember ObjHostelMember = db.HostelMembers.Find(id);
            if (ObjHostelMember == null)
            {
                return HttpNotFound();
            }
            return View(ObjHostelMember);
        }

        // POST: /HostelMember/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        { 
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                  
                    HostelMember ObjHostelMember = db.HostelMembers.Find(id);
                    db.HostelMembers.Remove(ObjHostelMember);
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
        // GET: /HostelMember/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        { 
            HostelMember ObjHostelMember = db.HostelMembers.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.HostelRoomId = new SelectList(db.HostelRooms, "Id", "RoomNo", ObjHostelMember.HostelRoomId);
ViewBag.UserId = new SelectList(db.Users, "Id", "UserName", ObjHostelMember.UserId);
ViewBag.StudentId = new SelectList(db.Students, "Id", "FullName", ObjHostelMember.StudentId);

            }
            
            return View(ObjHostelMember);
        }

        // POST: /HostelMember/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(HostelMember ObjHostelMember )
        {  
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); 
            try
            {
                if (ModelState.IsValid)
                { 
                    

                    db.Entry(ObjHostelMember).State = EntityState.Modified;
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

