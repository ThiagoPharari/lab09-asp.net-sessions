using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        // Método auxiliar para obtener la lista de productos desde Session
        private List<ProductModel> GetProducts()
        {
            if (Session["products"] == null)
            {
                // Inicializa la lista solo si no existe en sesión
                List<ProductModel> products = new List<ProductModel>
                {
                    new ProductModel { Id = 1, Name = "Manzana", Price = 10.5m, ExpirationDate = DateTime.Now.AddDays(10) },
                    new ProductModel { Id = 2, Name = "Leche", Price = 20.0m, ExpirationDate = DateTime.Now.AddDays(5) },
                    new ProductModel { Id = 3, Name = "Pan", Price = 5.0m, ExpirationDate = DateTime.Now.AddDays(2) }
                };
                Session["products"] = products;
            }
            return (List<ProductModel>)Session["products"];
        }

        // GET: Product
        public ActionResult Index()
        {
            var products = GetProducts();
            return View(products);
        }

        // GET: Product/Details/5
        public ActionResult Details(int id)
        {
            var products = GetProducts();
            var product = products.FirstOrDefault(x => x.Id == id);
            if (product == null)
                return HttpNotFound();
            return View(product);
        }

        // GET: Product/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var products = GetProducts();
                    // Generar nuevo Id
                    int newId = products.Any() ? products.Max(x => x.Id) + 1 : 1;
                    model.Id = newId;
                    products.Add(model);
                    Session["products"] = products;
                    return RedirectToAction("Index");
                }
                return View(model);
            }
            catch
            {
                return View(model);
            }
        }

        // GET: Product/Edit/5
        public ActionResult Edit(int id)
        {
            var products = GetProducts();
            var product = products.FirstOrDefault(x => x.Id == id);
            if (product == null)
                return HttpNotFound();
            return View(product);
        }

        // POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ProductModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var products = GetProducts();
                    var product = products.FirstOrDefault(x => x.Id == id);
                    if (product == null)
                        return HttpNotFound();

                    product.Name = model.Name;
                    product.Price = model.Price;
                    product.ExpirationDate = model.ExpirationDate;
                    Session["products"] = products;
                    return RedirectToAction("Index");
                }
                return View(model);
            }
            catch
            {
                return View(model);
            }
        }

        // GET: Product/Delete/5
        public ActionResult Delete(int id)
        {
            var products = GetProducts();
            var product = products.FirstOrDefault(x => x.Id == id);
            if (product == null)
                return HttpNotFound();
            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var products = GetProducts();
                var product = products.FirstOrDefault(x => x.Id == id);
                if (product != null)
                {
                    products.Remove(product);
                    Session["products"] = products;
                }
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
