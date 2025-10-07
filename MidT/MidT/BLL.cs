using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace BuisnessLayer
{
    internal class Employees
    {
        internal static int UpdateEmployees()
        {
            DataTable dt = Data.Employees.GetEmployees()
                           .GetChanges(DataRowState.Added | DataRowState.Modified);

            if ((dt != null) && (dt.Select("Age < 18").Length > 0))
            {
                MidT.Form1.msgAgeTooLow();
                Data.Employees.GetEmployees().RejectChanges();
                return -1;
            }
            else if ((dt != null) && (dt.Select("Age >= 120").Length > 0))
            {
                MidT.Form1.msgAgeTooHigh();
                Data.Employees.GetEmployees().RejectChanges();
                return -1;
            }
            else if ((dt != null) && (dt.Select("Salary < 15000").Length > 0))
            {
                MidT.Form1.msgSalaryTooLow();
                Data.Employees.GetEmployees().RejectChanges();
                return -1;
            }
            else
            {
                return Data.Employees.UpdateEmployees();
            }

        }
    }
    internal class Departments
    {
        internal static int UpdateDepartments()
        {
            return Data.Departments.UpdateDepartments();
        }
    }
}
