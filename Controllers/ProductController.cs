using Prevoyance__MachineTest.Models;
using Prevoyance__MachineTest.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Prevoyance__MachineTest.Controllers
{
    public class ProductController : Controller
    {
        private ProductDBEntities db = new ProductDBEntities();  


        public ActionResult Index()
        {
            var products = db.Products.ToList(); 
            var productViewModels = products.Select(p => new ProductViewModel
            {
                ProductId = p.ProductId,
                ProductCode = p.ProductCode,
                ProductName = p.ProductName,
                Price = p.Price,
                ImageFile = null            }).ToList();

            ViewBag.NewProduct = new ProductViewModel();

            return View(productViewModels);
        }




        public ActionResult Create()
        {
            return View();
        }


        [HttpPost]
        
        public ActionResult Create(ProductViewModel model)
        {
            if (ModelState.IsValid)
            {
                var product = new Product
                {
                    ProductCode = model.ProductCode,
                    ProductName = model.ProductName,
                    Price = model.Price
                };

                // Handle image upload
                if (model.ImageFile != null && model.ImageFile.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(model.ImageFile.FileName);
                    string path = Path.Combine(Server.MapPath("~/Images"), fileName);
                    model.ImageFile.SaveAs(path);
                    product.Image = "~/Images/" + fileName; // Save the path in the Image field
                }

                db.Products.Add(product);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(model);
        }

        
        public ActionResult Edit(int id)
            {
                var product = db.Products.Find(id);
                if (product == null)
                {
                    return HttpNotFound();
                }
                return View(product);
            }
    [HttpPost]
            public ActionResult Edit(Product product)
            {
                if (ModelState.IsValid)
                {
                    db.Entry(product).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                return View(product);
            }

            public ActionResult Delete(int id)
            {
                var product = db.Products.Find(id);
                if (product == null)
                {
                    return HttpNotFound();
                }
                return View(product);
            }

            [HttpPost, ActionName("Delete")]
            public ActionResult DeleteConfirmed(int id)
            {
                var product = db.Products.Find(id);
                if (product != null)
                {
                    db.Products.Remove(product);
                    db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
        }
    }