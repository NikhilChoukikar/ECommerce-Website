using Prevoyance__MachineTest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace Prevoyance__MachineTest.Controllers
{
    public class OrderController : Controller
    {
        private ProductDBEntities db = new ProductDBEntities();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult OrderSummary(string orderCode)
        {
            var order = db.Orders
                          .Include(o => o.OrderDetails.Select(od => od.Product))
                          .FirstOrDefault(o => o.OrderCode == orderCode);

            if (order == null)
            {
                return HttpNotFound();
            }

            return View(order);      }
    }
}