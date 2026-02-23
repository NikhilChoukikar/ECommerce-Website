using Prevoyance__MachineTest.Models.ViewModels;
using Prevoyance__MachineTest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace Prevoyance__MachineTest.Controllers
{

    public class CartController : Controller
    {

        

        private ProductDBEntities db = new ProductDBEntities();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult YourCart()
        {
            
            var cartItems = db.Carts.Include(c => c.Product).ToList(); 

            var cartViewModel = cartItems.Select(item => new CartItemViewModel
            {
                CartId = item.CartId,
                ProductId = item.ProductId ?? 0,
                ProductCode = item.Product.ProductCode ?? "N/A", 
                ProductName = item.Product.ProductName ?? "N/A", 
                Price = item.TotalPrice ?? 0,
                Quantity = item.Quantity ?? 0
            }).ToList();

            decimal totalAmount = cartViewModel.Sum(item => item.Price);
            decimal discount = totalAmount *0.20m;  
            decimal finalAmount = totalAmount - discount;

            var viewModel = new YourCartViewModel
            {
                CartItems = cartViewModel,
                TotalAmount = totalAmount,
                Discount = discount,
                FinalAmount = finalAmount
            };

            return View(viewModel);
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

        [HttpPost]
        //public ActionResult BuyNow()
        //{
        //    var cartItems = db.Carts.Include(c => c.Product).ToList();
        //    if (!cartItems.Any())
        //    {

        //        return RedirectToAction("Index");
        //    }


        //    var order = new Order
        //    {
        //        OrderCode = GenerateOrderCode(),
        //        TotalAmount = cartItems.Sum(item => item.TotalPrice),
        //        Discount = discount,
        //        NetAmount = cartItems.Sum(item => item.TotalPrice) - 2000m,
        //        OrderDetails = cartItems.Select(item => new OrderDetail
        //        {
        //            ProductId = item.ProductId,
        //            Quantity = item.Quantity,
        //            TotalPrice = item.TotalPrice
        //        }).ToList()
        //    };

        //                db.Orders.Add(order);
        //    db.SaveChanges();

        //                db.Carts.RemoveRange(cartItems);
        //    db.SaveChanges();

        //                return RedirectToAction("OrderSummary", "Order", new { orderCode = order.OrderCode });
        //}

        private string GenerateOrderCode()
        {
            return $"ORD-{DateTime.Now.ToString("yyyyMMddHHmmss")}";
        }


        public ActionResult BuyNow()
        {
            var cartItems = db.Carts.Include(c => c.Product).ToList();
            if (!cartItems.Any())
            {
                return RedirectToAction("Index");
            }

            // Calculate total amount
            decimal totalAmount = cartItems.Sum(item => item.TotalPrice ?? 0);

            // Calculate 20% discount
            decimal discount = totalAmount * 0.20m;

            // Create order
            var order = new Order
            {
                OrderCode = GenerateOrderCode(),
                TotalAmount = totalAmount,
                Discount = discount,
                NetAmount = totalAmount - discount,
                OrderDetails = cartItems.Select(item => new OrderDetail
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    TotalPrice = item.TotalPrice
                }).ToList()
            };

            db.Orders.Add(order);
            db.SaveChanges();

            db.Carts.RemoveRange(cartItems);
            db.SaveChanges();

            return RedirectToAction("OrderSummary", "Order", new { orderCode = order.OrderCode });
        }


        public ActionResult Delete(int id)
        {
            var cartItem = db.Carts.Find(id);
            if (cartItem != null)
            {
                db.Carts.Remove(cartItem);
                db.SaveChanges();
            }
            return RedirectToAction("YourCart"); 
        }

    }
}

