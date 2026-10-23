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
    public class GuardianController : BaseController
    {
        // GET: /Guardian/
        public ActionResult Index()
        {
            return View();
        }

        // GET Guardian/GetGrid
        public ActionResult GetGrid()
        {
            var tak = db.Guardians.ToArray();

            var result = from c in tak
                         select new string[] { c.Id.ToString(), Convert.ToString(c.Id),
            Convert.ToString(c.FullName),
            Convert.ToString(c.GuardianRelation_GuardianRelationId.Name),
            Convert.ToString(c.PhoneNumber),
            Convert.ToString(c.Profession),
            Convert.ToString(c.Address1),
            Convert.ToString(c.Address2),
            Convert.ToString(c.Religion),
            Convert.ToString(c.Role_RoleId.RoleName),
            Convert.ToString(c.Email),
            Convert.ToString(c.Password),
            Convert.ToString(c.ProfilePicture),
            Convert.ToString(c.About),
            Convert.ToString(c.AddedBy),
            Convert.ToString(c.DateAdded),
            Convert.ToString(c.ModifiedBy),
            Convert.ToString(c.DateModified),
             };
            return Json(new { aaData = result }, JsonRequestBehavior.AllowGet);
        }
        // GET: /Guardian/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Guardian ObjGuardian = db.Guardians.Find(id);
            if (ObjGuardian == null)
            {
                return HttpNotFound();
            }
            return View(ObjGuardian);
        }
        // GET: /Guardian/Create
        public ActionResult Create()
        {
            ViewBag.GuardianRelationId = new SelectList(db.GuardianRelations, "Id", "Name");
            ViewBag.RoleId = new SelectList(db.Roles, "Id", "RoleName",5);

            return View();
        }

        // POST: /Guardian/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(Guardian ObjGuardian, HttpPostedFileBase ProfilePicture, string HideImage1)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (ModelState.IsValid)
                {
                    if (ProfilePicture != null)
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(ProfilePicture, Server.MapPath("~/Uploads"));
                        ModelState.Clear();
                        ObjGuardian.ProfilePicture = fileName;
                    }
                    else
                    {
                        ObjGuardian.ProfilePicture = HideImage1;
                    }


                    db.Guardians.Add(ObjGuardian);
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
        // GET: /Guardian/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Guardian ObjGuardian = db.Guardians.Find(id);
            if (ObjGuardian == null)
            {
                return HttpNotFound();
            }
            ViewBag.GuardianRelationId = new SelectList(db.GuardianRelations, "Id", "Name", ObjGuardian.GuardianRelationId);
            ViewBag.RoleId = new SelectList(db.Roles, "Id", "RoleName", ObjGuardian.RoleId);

            return View(ObjGuardian);
        }

        // POST: /Guardian/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(Guardian ObjGuardian, HttpPostedFileBase ProfilePicture, string HideImage1)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (ModelState.IsValid)
                {
                    if (ProfilePicture != null)
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(ProfilePicture, Server.MapPath("~/Uploads"));
                        ModelState.Clear();
                        ObjGuardian.ProfilePicture = fileName;
                    }
                    else
                    {
                        ObjGuardian.ProfilePicture = HideImage1;
                    }


                    db.Entry(ObjGuardian).State = EntityState.Modified;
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
        // GET: /Guardian/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Guardian ObjGuardian = db.Guardians.Find(id);
            if (ObjGuardian == null)
            {
                return HttpNotFound();
            }
            return View(ObjGuardian);
        }

        // POST: /Guardian/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {

                Guardian ObjGuardian = db.Guardians.Find(id);
                db.Guardians.Remove(ObjGuardian);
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
        // GET: /Guardian/MultiViewIndex/5
        public ActionResult MultiViewIndex(int? id)
        {
            Guardian ObjGuardian = db.Guardians.Find(id);
            ViewBag.IsWorking = 0;
            if (id > 0)
            {
                ViewBag.IsWorking = id;
                ViewBag.GuardianRelationId = new SelectList(db.GuardianRelations, "Id", "Name", ObjGuardian.GuardianRelationId);
                ViewBag.RoleId = new SelectList(db.Roles, "Id", "RoleName", ObjGuardian.RoleId);

            }

            return View(ObjGuardian);
        }

        // POST: /Guardian/MultiViewIndex/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult MultiViewIndex(Guardian ObjGuardian, HttpPostedFileBase ProfilePicture, string HideImage1)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                if (ModelState.IsValid)
                {
                    if (ProfilePicture != null)
                    {
                        var fileName = MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(ProfilePicture, Server.MapPath("~/Uploads"));
                        ModelState.Clear();
                        ObjGuardian.ProfilePicture = fileName;
                    }
                    else
                    {
                        ObjGuardian.ProfilePicture = HideImage1;
                    }


                    db.Entry(ObjGuardian).State = EntityState.Modified;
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
        public ActionResult StudentGetGrid(int id = 0)
        {
            var tak = db.Students.Where(i => i.GuardianId == id).ToArray();

            var result = from c in tak
                         select new string[] { Convert.ToString(c.Id),Convert.ToString(c.Id),
                Convert.ToString(c.FullName),
                Convert.ToString(c.GuardianId),
                Convert.ToString(c.PhoneNumber),
                Convert.ToString(c.DateOfBirth),
                Convert.ToString(c.Address1),
                Convert.ToString(c.Address2),
                Convert.ToString(c.Religion),
                Convert.ToString(c.Role_RoleId.RoleName),Convert.ToString(c.Email),
                Convert.ToString(c.Password),
                Convert.ToString(c.ProfilePicture),
                Convert.ToString(c.Gender_GenderId.Name),Convert.ToString(c.BloodGroup),
                Convert.ToString(c.Classes_ClassId.ClassName),Convert.ToString(c.Section_SectionId.SectionName),Convert.ToString(c.RollNumber),
                Convert.ToString(c.RegistrationNo),
                Convert.ToString(c.Discount),
                Convert.ToString(c.About),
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

