using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using TourManagementSystem; // Adjust namespace

namespace TourManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        // Connection string name from Web.config
        private string connString = ConfigurationManager.ConnectionStrings["TourDB"].ConnectionString;

        public ActionResult Index()
        {
            List<Tour> tours = new List<Tour>();

            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    string query = "SELECT TourID, TourName, Price, Duration, Description FROM Tours";
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        tours.Add(new Tour
                        {
                            TourID = (int)reader["TourID"],
                            TourName = reader["TourName"].ToString(),
                            Price = (decimal)reader["Price"],
                            Duration = reader["Duration"].ToString(),
                            Description = reader["Description"].ToString()
                        });
                    }
                }
            }
            catch
            {
                tours = new List<Tour>(); // fallback if DB fails
            }

            return View(tours);
        }

        public ActionResult About() { return View(); }
        public ActionResult Contact() { return View(); }
    }
}
