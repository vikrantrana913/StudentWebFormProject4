using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentWebFormProject4.Model
{
    public class Student
    {

        public int StudentID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int CountryID { get; set; }
        public int StateID { get; set; }
        public int CityID { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
    }
}