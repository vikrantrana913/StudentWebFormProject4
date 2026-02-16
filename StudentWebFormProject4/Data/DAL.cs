using StudentWebFormProject4.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace StudentWebFormProject4.Data
{
    public class DAL
    {

        string cs = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        public DataTable GetCountries()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter("sp_GetCountries", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetStates(int countryID)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter("sp_GetStatesByCountry", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@CountryID", countryID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetCities(int stateID)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter("sp_GetCitiesByState", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@StateID", stateID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }

        }

        public void InsertStudent(Student S)
        {
            SqlConnection con = new SqlConnection(cs);
            SqlCommand cmd = new SqlCommand("sp_InsertStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FirstName",S.FirstName);
            cmd.Parameters.AddWithValue("@LastName",S.LastName);
            cmd.Parameters.AddWithValue("@Email",S.Email);
            cmd.Parameters.AddWithValue("@Gender",S.Gender);
            cmd.Parameters.AddWithValue("@DateOfBirth",S.DateOfBirth);
            cmd.Parameters.AddWithValue("@CountryID",S.CountryID);
            cmd.Parameters.AddWithValue("@StateID",S.StateID);
            cmd.Parameters.AddWithValue("@CityID",S.CityID);
            cmd.Parameters.AddWithValue("@Address",S.Address);
            cmd.Parameters.AddWithValue("@IsActive",S.IsActive);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public DataTable GetStudents()
        {
            using(SqlConnection con=new SqlConnection(cs))
            {
                SqlDataAdapter da=new SqlDataAdapter("sp_GetStudents", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void DeleteStudent(int id)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteStudent", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StudentID", id);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        public void UpdateStudent(int id,Student student)
        {
            using(SqlConnection con=new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateStudent", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StudentID", id);
                cmd.Parameters.AddWithValue("@FirstName", student.FirstName);
                cmd.Parameters.AddWithValue("@LastName", student.LastName);
                cmd.Parameters.AddWithValue("@Email", student.Email);
                cmd.Parameters.AddWithValue("@Gender", student.Gender);
                cmd.Parameters.AddWithValue("@DateOfBirth", student.DateOfBirth);
                cmd.Parameters.AddWithValue("@CountryID", student.CountryID);
                cmd.Parameters.AddWithValue("@StateID", student.StateID);
                cmd.Parameters.AddWithValue("@CityID", student.CityID);
                cmd.Parameters.AddWithValue("@Address", student.Address);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
    }
}