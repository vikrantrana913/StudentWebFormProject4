using StudentWebFormProject4.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace StudentWebFormProject4.Model
{
    public class StudentBL
    {

        DAL dal = new DAL();

        public void SaveStudent(Student s)
        {
            if (string.IsNullOrEmpty(s.FirstName))
                throw new Exception("First name is required");
            dal.InsertStudent(s);
        }

        public DataTable GetAllStudents()
        {
            return dal.GetStudents();
        }

        public void DeleteStudent(int id)
        {
            dal.DeleteStudent(id);
        }

        public void EditStudent(Student s,int id)
        {
            dal.UpdateStudent(id,s);
        }

        public DataTable GetCountries() => dal.GetCountries();
        public DataTable GetStates(int countryID) => dal.GetStates(countryID);

        public DataTable GetCities(int StateID) => dal.GetCities(StateID);
    }
}