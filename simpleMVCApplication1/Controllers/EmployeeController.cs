using simpleMVCApplication1.Models;
using simpleMVCApplication1.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace simpleMVCApplication1.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult Index()
        {
            Employee employee = new Employee() { Id=1, Name="pragati"};
            Department department = new Department() { Id=101,Name="E&TC"};
            Eductional eductional = new Eductional() { Id=1001,PassingYear=2025};
            EmployeeViewModel employeeviewModel = new EmployeeViewModel()
            {
                PersonalDetails = employee,
                DepartmentDetails = department,
                EductionalDetails = eductional,
            };
            return View(employeeviewModel);
        }
    }
}