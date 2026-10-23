using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SeekerGateway.ModelDto;
using SeekerGateway.Models;
namespace SeekerGateway.Controllers
{
    public class HomeController : BaseController
    {
        private readonly SIContext db;
        public HomeController(SIContext _db)
        {
            this.db = _db;
        }

        public ActionResult Index()
        {
            HomeDto home = new HomeDto();
             
            home.Role = db.Roles.Count();
            home.User = db.Users.Count();
            home.Assignment = db.Assignments.Count();
            home.EmailMessage = db.EmailMessages.Count();
            home.Employee = db.Users.Count(i => i.RoleId>4);
            home.Expense = db.Expenses.Count() > 0 ? db.Expenses.Sum(i => i.Amount) : 0;
            home.FileManager = db.MyDocuments.Count();
            home.Guardian = db.Guardians.Count();
            home.HostelMember = db.HostelMembers.Count();
            home.Income = db.Incomes.Count() > 0 ? db.Incomes.Sum(i => i.Amount) : 0;
            home.LibraryMember = db.LibraryMembers.Count();
            home.News = db.Newss.Count();
            home.Notice = db.Notices.Count();
            home.Student = db.Students.Count();
            home.TransportMember = db.TransportMembers.Count();
            home.Visitor = db.Visitors.Count();
            home.Teacher = db.Users.Count(i => i.Role_RoleId.RoleName == "Teacher");
            home.Accountant = db.Users.Count(i => i.Role_RoleId.RoleName == "Accountant");
            home.Librarian = db.Users.Count(i => i.Role_RoleId.RoleName == "Librarian");
            home.Receptioniast = db.Users.Count(i => i.Role_RoleId.RoleName == "Receptioniast");
            home.Servent = db.Users.Count(i => i.Role_RoleId.RoleName == "Servent");


            return View(home); 
        }


        public class DateTable
        {
            public DateTime DateAdded { get; set; }

        }


        public JsonResult LineChart(int lastDay)
        { 
            List<GraphData> dataList = new List<GraphData>();

            var LastDays = DateTime.Now.Date.AddDays(-lastDay);
             
            var LastRegister =db.Users.Where(i => i.DateOfJoining >= LastDays).ToArray();

            for (int i = 0; i < lastDay; i++)
            {
                var dateDynamic = DateTime.Now.Date.AddDays(-i);
                int year = dateDynamic.Year;
                int month = dateDynamic.Month;
                int day = dateDynamic.Day;

                DateTime newDate = new DateTime(year, month, day);
                var hav = LastRegister.Count(j => j.DateOfJoining.Date == newDate.Date);
                if (hav > 0)
                {
                    GraphData gdata = new GraphData();
                    gdata.label = newDate.ToString("yyyy-MM-dd");
                    gdata.value = hav;
                    dataList.Add(gdata);
                }
                else
                {
                    GraphData gdata = new GraphData();
                    gdata.label = newDate.ToString("yyyy-MM-dd");
                    gdata.value = 0;
                    dataList.Add(gdata);
                }

            }

            return Json(dataList, JsonRequestBehavior.AllowGet);
        }
        private class GraphData
        {
            public string label { get; set; }
            public int value { get; set; }
        }


    }
}
