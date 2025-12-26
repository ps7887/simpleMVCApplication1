using simpleMVCApplication1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace simpleMVCApplication1.ViewModel
{
    public class EmployeeViewModel
    {
        public Employee PersonalDetails {  get; set; }
        public Department DepartmentDetails {  get; set; }
        public Eductional EductionalDetails { get; set; }
    }
}