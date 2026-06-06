using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using TourManagementSystem;

namespace TourManagementSystem.Controllers
{
    public class CartController : Controller
    {
        private TourDBEntities db = new TourDBEntities();

        // Initialize Cart List in Session
        private List<CartItem> GetCart()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }

        // Add a Tour to Cart
        public ActionResult AddToCart(int tourId)
        {
            var tour = db.Tours.Find(tourId);
            if (tour == null)
                return HttpNotFound();

            var cart = GetCart();

            var existingItem = cart.FirstOrDefault(c => c.Tour.TourID == tourId);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem { Tour = tour, Quantity = 1 });
            }

            Session["Cart"] = cart;

            return RedirectToAction("ViewCart");
        }

        // View Cart Page
        public ActionResult ViewCart()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Users");

            // Get the cart from session
            var cart = Session["Cart"] as List<CartItem>;

            // ✅ Prevent null reference error
            if (cart == null)
                cart = new List<CartItem>();

            return View(cart);
        }



        // Remove Item
        public ActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.Tour.TourID == id);
            if (item != null)
            {
                cart.Remove(item);
            }
            Session["Cart"] = cart;
            return RedirectToAction("ViewCart");
        }

        // Clear Cart
        public ActionResult ClearCart()
        {
            Session["Cart"] = new List<CartItem>();
            return RedirectToAction("ViewCart");
        }

        // Checkout Page (no payments)
        public ActionResult Checkout()
        {
            var cart = GetCart();
            if (cart.Count == 0)
                return RedirectToAction("Index", "Tours");

            // Here you could save orders to DB if you want.
            return View(cart);
        }
    }

    // In-memory model for Cart items
    public class CartItem
    {
        public Tour Tour { get; set; }
        public int Quantity { get; set; }
    }
}
