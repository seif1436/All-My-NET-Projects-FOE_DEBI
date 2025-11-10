
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Assignment2.ViewModels 
{
    public class DeptStudentReportViewModel
    {
      
        public string DepartmentName { get; set; }

   
        public string DepartmentState { get; set; }

     
        public List<SelectListItem> OldStudentsDropdown { get; set; }

       
        public DeptStudentReportViewModel()
        {
            OldStudentsDropdown = new List<SelectListItem>();
        }
    }
}