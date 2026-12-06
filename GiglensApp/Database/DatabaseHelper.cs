using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;

namespace GiglensApp
{
    public class DatabaseHelper
    {
        private string _connectionString;

        public DatabaseHelper()
        {
            _connectionString =
                @"Server=localhost;Database=GiglensDB;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        public string GetConnectionSummary()
        {
            SqlConnectionStringBuilder builder =
                new SqlConnectionStringBuilder(_connectionString);

            return "Server: " + builder.DataSource +
                   " | Database: " + builder.InitialCatalog +
                   " | Windows Auth: " + builder.IntegratedSecurity;
        }

        public bool TestConnection(out string message)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("SELECT 1", conn))
                    {
                        cmd.ExecuteScalar();
                    }
                }

                message = "Connected successfully";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }

        // =========================
        // GET ALL JOBS
        // =========================
        public DataTable GetAllJobs()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Jobs";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // =========================
        // SEARCH JOBS
        // =========================
        public DataTable SearchJobs(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT * FROM Jobs
                    WHERE JobTitle LIKE @kw
                    OR Location LIKE @kw
                    OR Skills LIKE @kw";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // =========================
        // FILTER BY EXPERIENCE
        // =========================
        public DataTable GetJobsByExperience(string level)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Jobs WHERE ExperienceLevel = @level";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@level", level);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // =========================
        // CHART DATA (OPTIONAL FOR FUTURE)
        // =========================
        public DataTable GetJobsForChart()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT ExperienceLevel, COUNT(*) AS TotalJobs
                    FROM Jobs
                    GROUP BY ExperienceLevel";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public int GetTotalJobs()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Jobs", conn);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public int GetTotalCompanies()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(DISTINCT CompanyName) FROM Jobs", conn);

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public int GetSeniorJobs()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Jobs WHERE ExperienceLevel = 'Senior Level'", conn);

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public int GetRemoteJobs()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Jobs WHERE Location LIKE '%Remote%'", conn);

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public decimal GetAverageSalary()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT AVG(Salary) FROM Jobs";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();

                object result = cmd.ExecuteScalar();
                return result == DBNull.Value || result == null ? 0 : Convert.ToDecimal(result);
            }
        }
        public decimal GetHighestSalary()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT MAX(Salary) FROM Jobs";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();

                object result = cmd.ExecuteScalar();
                return result == DBNull.Value || result == null ? 0 : Convert.ToDecimal(result);
            }
        }
        public string GetHighestSalaryJob()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
        SELECT TOP 1 JobTitle
        FROM Jobs
        ORDER BY Salary DESC";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();

                object result = cmd.ExecuteScalar();
                return result == DBNull.Value || result == null ? "No data" : result.ToString();
            }
        }
        public string GetTopPayingRole()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
        SELECT TOP 1 JobTitle
        FROM Jobs
        GROUP BY JobTitle
        ORDER BY AVG(Salary) DESC";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();

                object result = cmd.ExecuteScalar();
                return result == DBNull.Value || result == null ? "No data" : result.ToString();
            }
        }
        public DataTable GetEmploymentTypeSalary()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
        SELECT EmploymentType,
               AVG(Salary) AS AvgSalary
        FROM Jobs
        GROUP BY EmploymentType";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;
            }
        }
        public DataTable GetSalaryByJobTitle()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
        SELECT JobTitle, AVG(Salary) AS AvgSalary
        FROM Jobs
        GROUP BY JobTitle
        ORDER BY AvgSalary DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }
        public string GetTopCountry()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
        SELECT TOP 1 Location
        FROM Jobs
        GROUP BY Location
        ORDER BY COUNT(*) DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                object result = cmd.ExecuteScalar();
                return result == DBNull.Value || result == null ? "No data" : result.ToString();
            }
        }
        public int GetTotalCountries()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(DISTINCT Location) FROM Jobs";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public DataTable GetJobsByCountry()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
        SELECT Location, COUNT(*) AS TotalJobs
        FROM Jobs
        GROUP BY Location";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }
        public DataTable GetTopCountries()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
        SELECT TOP 10 Location, COUNT(*) AS TotalJobs
        FROM Jobs
        GROUP BY Location
        ORDER BY TotalJobs DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public DataTable GetAverageSalaryByExperience()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
        SELECT ExperienceLevel,
               AVG(Salary) AS AvgSalary,
               COUNT(*) AS TotalJobs
        FROM Jobs
        GROUP BY ExperienceLevel
        ORDER BY AvgSalary DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public DataTable GetTopSkills(int topCount)
        {
            DataTable jobs = GetAllJobs();
            Dictionary<string, int> skillCounts =
                new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (DataRow row in jobs.Rows)
            {
                string skills = Convert.ToString(row["Skills"]);
                if (string.IsNullOrWhiteSpace(skills)) continue;

                foreach (string part in skills.Split(','))
                {
                    string skill = part.Trim();
                    if (skill.Length == 0) continue;

                    if (!skillCounts.ContainsKey(skill))
                    {
                        skillCounts[skill] = 0;
                    }

                    skillCounts[skill]++;
                }
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("Skill", typeof(string));
            dt.Columns.Add("TotalJobs", typeof(int));

            foreach (KeyValuePair<string, int> item in skillCounts
                .OrderByDescending(x => x.Value)
                .ThenBy(x => x.Key)
                .Take(topCount))
            {
                dt.Rows.Add(item.Key, item.Value);
            }

            return dt;
        }
    }
}
