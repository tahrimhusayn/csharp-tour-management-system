using System.Linq;
using System.Web.Mvc;

namespace TourManagementSystem.Controllers
{
    public class UsersController : Controller
    {
        TourDBEntities db = new TourDBEntities();

        // Signup (Register)
        public ActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Signup(User user)
        {
            if (ModelState.IsValid)
            {
                // Default role: Customer
                user.Role = "Customer";
                db.Users.Add(user);
                db.SaveChanges();
                ViewBag.Message = "Signup successful! Please login.";
                return RedirectToAction("Login");
            }
            return View(user);
        }

        // LOGIN (GET)
        public ActionResult Login()
        {
            return View();
        }

        // LOGIN (POST)
        [HttpPost]
        public ActionResult Login(string Email, string Password)
        {
            var user = db.Users.FirstOrDefault(x => x.Email == Email && x.Password == Password);

            if (user != null)
            {
                // Store session info
                Session["UserID"] = user.UserID;
                Session["FullName"] = user.FullName;
                Session["Role"] = user.Role;

                // Redirect based on role
                if (user.Role == "Admin")
                    return RedirectToAction("AdminDashboard");
                else if (user.Role == "Manager")
                    return RedirectToAction("ManagerDashboard");
                else
                    return RedirectToAction("Index", "Tours"); // normal user → tours page
            }

            ViewBag.Message = "Invalid Email or Password";
            return View();
        }

        // Admin Dashboard
        public ActionResult AdminDashboard()
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
                return RedirectToAction("Login");
            return View();
        }

        // Manager Dashboard
        public ActionResult ManagerDashboard()
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
                return RedirectToAction("Login");
            return View();
        }

        public ActionResult UserDashboard()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login");

            return View();
        }

        public ActionResult Logout()
        {
            // Clear all session data
            Session.Clear();      // Removes all session variables
            Session.Abandon();    // Ends the session

            // Redirect to Login page
            return RedirectToAction("Login");
        }
    }
}
