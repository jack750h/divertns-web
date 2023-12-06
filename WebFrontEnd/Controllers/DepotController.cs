using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class DepotController : Controller
    {
        private readonly DepotService service = new DepotService();

        public ActionResult Index()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetDepotLocations());
        }

        public ActionResult EditDepot(int depotID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.QCIntervals = service.GetQCIntervals();

            return View(service.GetDepot(depotID));
        }

        [HttpPost]
        public ActionResult EditDepot(Depot info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.QCIntervals = service.GetQCIntervals();

            if (string.IsNullOrEmpty(info.DepotCard) || string.IsNullOrWhiteSpace(info.DepotCard) ||  info.DepotCard.Length > 7)
            {
                ViewBag.Msg = "Depot Card is required and cannot be more than 7 characters!";
                return View(info);
            }
            string firstTwoDigits = GetFirstTwoDigits(info.DepotCard);
            if (firstTwoDigits.ToUpper() != "ED")
            {
                ViewBag.Msg = "Depot Card must start with 'ED'!";
                return View(info);
            }
            if (!CalculateMod43CheckDigit(info.DepotCard))
            {
                ViewBag.Msg = "Depot Card is not in valid format (check digit error)!";
                return View(info);
            }
            if (service.DoesDepotCardExist(info.DepotCard))
            if (string.IsNullOrEmpty(info.DepotName) || string.IsNullOrWhiteSpace(info.DepotName) || info.DepotName.Length > 50)
            {
                ViewBag.Msg = "Depot Name is required and cannot be more than 50 characters!";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.DepotAddress) || string.IsNullOrWhiteSpace(info.DepotAddress))
                info.DepotAddress = "";
            if (string.IsNullOrEmpty(info.DepotPhoneNumber) || string.IsNullOrWhiteSpace(info.DepotPhoneNumber))
                info.DepotPhoneNumber = "";
            if (!service.EditDepot(info))
            {
                ViewBag.Msg = "There was a problem saving that depot, please screenshot this entire page and submit a ticket at: https://advateksupport.azurewebsites.net/Home/";
                return View(info);
            }

            return RedirectToAction("Index");
        }

        public ActionResult AddDepot()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.QCIntervals = service.GetQCIntervals();

            return View(new Depot());
        }

        [HttpPost]
        public ActionResult AddDepot(Depot info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.QCIntervals = service.GetQCIntervals();

            if (string.IsNullOrEmpty(info.DepotCard) || string.IsNullOrWhiteSpace(info.DepotCard) || info.DepotCard.Length > 7)
            {
                ViewBag.Msg = "Depot Card is required and cannot be more than 7 characters!";
                return View(info);
            }
            string firstTwoDigits = GetFirstTwoDigits(info.DepotCard);
            if (firstTwoDigits.ToUpper() != "ED")
            {
                ViewBag.Msg = "Depot Card must start with 'ED'!";
                return View(info);
            }
            if (!CalculateMod43CheckDigit(info.DepotCard))
            {
                ViewBag.Msg = "Depot Card is not in valid format (check digit error)!";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.DepotName) || string.IsNullOrWhiteSpace(info.DepotName) || info.DepotName.Length > 50)
            {
                ViewBag.Msg = "Depot Name is required and cannot be more than 50 characters!";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.DepotAddress) || string.IsNullOrWhiteSpace(info.DepotAddress))
                info.DepotAddress = "";
            if (string.IsNullOrEmpty(info.DepotPhoneNumber) || string.IsNullOrWhiteSpace(info.DepotPhoneNumber))
                info.DepotPhoneNumber = "";
            if (!service.AddDepot(info))
            {
                ViewBag.Msg = "There was a problem creating that depot, please screenshot this entire page and submit a ticket at: https://advateksupport.azurewebsites.net/Home/";
                return View(info);
            }

            return RedirectToAction("Index");
        }

        public ActionResult EnableDisableDepot(int depotID, bool value)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.EnableDisableDepot(depotID, value);

            return RedirectToAction("Index");
        }

        private static string GetFirstTwoDigits(string input)
        {
            if (input.Length >= 2)
                return input.Substring(0, 2);

            return input;
        }

        private static bool CalculateMod43CheckDigit(string input)
        {
            int value = 0;

            for (int index = 0; index < input.Length; index++)
            {
                char currentChar = input[index];

                if (index < input.Length - 1)
                {
                    value += GetCheckDigitValue(currentChar);
                }
            }

            char checkDigit = input[input.Length - 1];
            int checkDigitValue = GetCheckDigitValue(checkDigit);
            int mod43LeftoverValue = value % 43;

            return mod43LeftoverValue == checkDigitValue;
        }

        private static int GetCheckDigitValue(char digit)
        {
            switch (digit)
            {
                case '0': return 0;
                case '1': return 1;
                case '2': return 2;
                case '3': return 3;
                case '4': return 4;
                case '5': return 5;
                case '6': return 6;
                case '7': return 7;
                case '8': return 8;
                case '9': return 9;
                case 'A': return 10;
                case 'B': return 11;
                case 'C': return 12;
                case 'D': return 13;
                case 'E': return 14;
                case 'F': return 15;
                case 'G': return 16;
                case 'H': return 17;
                case 'I': return 18;
                case 'J': return 19;
                case 'K': return 20;
                case 'L': return 21;
                case 'M': return 22;
                case 'N': return 23;
                case 'O': return 24;
                case 'P': return 25;
                case 'Q': return 26;
                case 'R': return 27;
                case 'S': return 28;
                case 'T': return 29;
                case 'U': return 30;
                case 'V': return 31;
                case 'W': return 32;
                case 'X': return 33;
                case 'Y': return 34;
                case 'Z': return 35;
                case '-': return 36;
                case '.': return 37;
                case ' ': return 38;
                case '$': return 39;
                case '/': return 40;
                case '+': return 41;
                case '%': return 42;
                default: return 0;
            }
        }
    }
}