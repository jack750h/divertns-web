using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductService service = new ProductService();

        public ActionResult Index()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetProducts());
        }

        public ActionResult EditProduct(int productID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetProduct(productID));
        }

        [HttpPost]
        public ActionResult EditProduct(Product info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.ProductName) || string.IsNullOrWhiteSpace(info.ProductName) || info.ProductName.Length > 50)
            {
                ViewBag.Msg = "Product Name is required and cannot be more than 50 characters!";
                return View(info);
            }
            if (!info.MinimumQuantity.HasValue)
            {
                ViewBag.Msg = "Minimum Quantity is required!";
                return View(info);
            }
            if (info.MinimumQuantity.Value <= 0)
            {
                ViewBag.Msg = "Minimum Quantity cannot be less than or equal to zero!";
                return View(info);
            }
            if (!info.MaximumQuantity.HasValue)
            {
                ViewBag.Msg = "Maximum Quantity is required!";
                return View(info);
            }
            if (info.MaximumQuantity.Value <= 0)
            {
                ViewBag.Msg = "Maximum Quantity cannot be less than or equal to zero!";
                return View(info);
            }
            if (info.MinimumQuantity.Value > info.MaximumQuantity.Value)
            {
                ViewBag.Msg = "Minimum Quantity cannot be more than Maximum Quantity!";
                return View(info);
            }
            if (!service.EditProduct(info))
            {
                ViewBag.Msg = "There was a problem saving that product, please screenshot this entire page and submit a ticket at: https://advateksupport.azurewebsites.net/Home/";
                return View(info);
            }

            return RedirectToAction("Index");
        }

        public ActionResult AddProduct()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(new Product());
        }

        [HttpPost]
        public ActionResult AddProduct(Product info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.ProductName) || string.IsNullOrWhiteSpace(info.ProductName) || info.ProductName.Length > 50)
            {
                ViewBag.Msg = "Product Name is required and cannot be more than 50 characters!";
                return View(info);
            }
            if (!info.MinimumQuantity.HasValue)
            {
                ViewBag.Msg = "Minimum Quantity is required!";
                return View(info);
            }
            if (info.MinimumQuantity.Value <= 0)
            {
                ViewBag.Msg = "Minimum Quantity cannot be less than or equal to zero!";
                return View(info);
            }
            if (!info.MaximumQuantity.HasValue)
            {
                ViewBag.Msg = "Maximum Quantity is required!";
                return View(info);
            }
            if (info.MaximumQuantity.Value <= 0)
            {
                ViewBag.Msg = "Maximum Quantity cannot be less than or equal to zero!";
                return View(info);
            }
            if (info.MinimumQuantity.Value > info.MaximumQuantity.Value)
            {
                ViewBag.Msg = "Minimum Quantity cannot be more than Maximum Quantity!";
                return View(info);
            }
            if (!service.AddProduct(info))
            {
                ViewBag.Msg = "There was a problem creating that product, please screenshot this entire page and submit a ticket at: https://advateksupport.azurewebsites.net/Home/";
                return View(info);
            }

            return RedirectToAction("Index");
        }

        public ActionResult EnableDisableProduct(int productID, bool value)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.EnabledDisableProduct(productID, value);

            return RedirectToAction("Index");
        }
    }
}