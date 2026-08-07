using EmployeeManagement.Models;
using EmployeeManagement.Repository.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeManagement.Repository.Implementations
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IConfiguration _configuration;

        public EmployeeRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public bool SaveEmployee(Employee employee)
        {
            using SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            using SqlCommand cmd = new SqlCommand("Proc_SaveEmployee1", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@EmployeeName", employee.EmployeeName);
            cmd.Parameters.AddWithValue("@Email", employee.Email);
            cmd.Parameters.AddWithValue("@Mobile", employee.Mobile);
            cmd.Parameters.AddWithValue("@Gender", employee.Gender);
            cmd.Parameters.AddWithValue("@Department", employee.Department);
            cmd.Parameters.AddWithValue("@Salary", employee.Salary);
            cmd.Parameters.AddWithValue("@Address", employee.Address);

            con.Open();

            int result = cmd.ExecuteNonQuery();

            return result > 0;
        }
        public List<Employee> GetEmployees()
        {
            List<Employee> list = new List<Employee>();

            using SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            using SqlCommand cmd = new SqlCommand("Proc_GetEmployees1", con);

            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Employee emp = new Employee();

                emp.EmployeeId = Convert.ToInt32(dr["EmployeeId"]);
                emp.EmployeeName = dr["EmployeeName"].ToString();
                emp.Email = dr["Email"].ToString();
                emp.Mobile = dr["Mobile"].ToString();
                emp.Gender = dr["Gender"].ToString();
                emp.Department = dr["Department"].ToString();
                emp.Salary = Convert.ToDecimal(dr["Salary"]);
                emp.Address = dr["Address"].ToString();

                list.Add(emp);
            }

            return list;
        }
    }
}