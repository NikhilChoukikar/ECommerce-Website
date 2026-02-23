using Prevoyance__MachineTest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using Prevoyance__MachineTest.Models.ViewModels;

namespace Prevoyance__MachineTest.Controllers
{
    public class ProductListController : Controller
    {
        
        private ProductDBEntities db = new ProductDBEntities();

        public ActionResult Index()
        {
            var products = db.Products.ToList();

            var cartItems = db.Carts.Include(c => c.Product).ToList()
                .Select(cart => new CartItemViewModel
                {
                    CartId = cart.CartId,
                    ProductId = cart.ProductId ?? 0,
                    ProductName = cart.Product?.ProductName ?? "N/A",
                    ProductCode = cart.Product?.ProductCode ?? "N/A",
                    Price = cart.Product?.Price ?? 0,
                    Quantity = cart.Quantity ?? 0
                }).ToList();

            var model = new Tuple<IEnumerable<Product>, IEnumerable<CartItemViewModel>>(products, cartItems);
            return View(model);
        }


        public ActionResult Cart()
        {
            var cartItems = db.Carts.Include(c => c.Product).ToList(); 
            var cartViewModel = cartItems.Select(item => new CartItemViewModel
            {
                CartId = item.CartId,
                ProductId= item.ProductId??0,
                ProductCode = item.Product.ProductCode ?? "N/A", 
                ProductName = item.Product.ProductName?? "N/A", 
                Price = item.TotalPrice??0,
                Quantity = item.Quantity??0
            }).ToList();

            return View(cartViewModel);
        }

        [HttpPost]
        public ActionResult AddToCart(int productId, int quantity)
        {
            var product = db.Products.Find(productId);
            if (product != null)
            {
                var cartItem = new Cart
                {
                    ProductId = productId,
                    Quantity = quantity,
                    TotalPrice = product.Price * quantity,
                };
                db.Carts.Add(cartItem);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var cartItem = db.Carts.Find(id);
            if (cartItem != null)
            {
                db.Carts.Remove(cartItem);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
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

            return View(order);       }
    }


}
    