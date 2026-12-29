using EShop.DataAccess.Repository.IRepository;
using EShop.Models;
using EShop.Models.ViewModels;
using EShop.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }
        public IActionResult Index()
        {
            var products = _unitOfWork.Product.GetAll(includeProperties: "Category");

            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ProductVM productVM = new()
            {
                Product = new Product(),
                CategoryList = _unitOfWork.Category.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString(),
                })
            };

            return View(productVM);
        }

        [HttpPost]
        public IActionResult Create(ProductVM productVM, IFormFile[]? files)
        {


            if (ModelState.IsValid)
            {
                _unitOfWork.Product.Add(productVM.Product);
                _unitOfWork.Save();

                string wwwRoot = _webHostEnvironment.WebRootPath;
                if (files != null && files.Length > 0)
                {
                    foreach (var file in files)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                        var productPath = Path.Combine(wwwRoot, @"images\product");

                        using (var fileStream = new FileStream(
                            Path.Combine(productPath, fileName), FileMode.Create))
                        {
                            file.CopyTo(fileStream);
                        }

                        ProductImage productImage = new ProductImage
                        {
                            ImageUrl = "/images/product/" + fileName,
                            ProductId = productVM.Product.Id,
                        };
                        _unitOfWork.ProductImage.Add(productImage);
                    }
                    _unitOfWork.Save();

                }
                TempData["success"] = "Product Added Successfully";
                return RedirectToAction("Index");
            }
            productVM.CategoryList = _unitOfWork.Category.GetAll().Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.Id.ToString(),
            });

            return View(productVM);
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound();

            ProductVM productVM = new()
            {
                Product = _unitOfWork.Product.Get(x => x.Id == id),
                CategoryList = _unitOfWork.Category.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString(),
                })

            };

            if (productVM.Product == null)
            {
                return NotFound();
            }
            return View(productVM);
        }

        [HttpPost]
        public IActionResult Edit(ProductVM productVM, IFormFile[]? files)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Product.Update(productVM.Product);
                _unitOfWork.Save();

                string wwwRoot = _webHostEnvironment.WebRootPath;
                if (files != null && files.Length > 0)
                {
                    foreach (var file in files)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                        var productPath = Path.Combine(wwwRoot, @"images\product");
                        using (var filestream = new FileStream(
                            Path.Combine(productPath, fileName), FileMode.Create))
                        {
                            file.CopyTo(filestream);
                        }
                        ProductImage productImage = new ProductImage
                        {
                            ImageUrl = "/images/product/" + fileName,
                            ProductId = productVM.Product.Id,
                        };
                        _unitOfWork.ProductImage.Add(productImage);
                    }
                    _unitOfWork.Save();
                }
                TempData["success"] = "Product Update Successfully";
                return RedirectToAction("Index");
            }
            productVM.CategoryList = _unitOfWork.Category.GetAll().Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.Id.ToString(),
            });

            return View(productVM);
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            ProductVM productVM = new()
            {
                Product = _unitOfWork.Product.Get(x => x.Id == id, includeProperties: "Category")
            };

            if (productVM.Product == null)
            {
                return NotFound();
            }
            return View(productVM);
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeletePost(int? id)
        {
            var product = _unitOfWork.Product.Get(x => x.Id == id,includeProperties:"ProductImages");

            if (product == null)
            {
                return NotFound();
            }
            foreach (var item in product.ProductImages)
            {
                if (!string.IsNullOrEmpty(item.ImageUrl))
                {
                    string imagePath = Path.Combine(
                        _webHostEnvironment.WebRootPath,
                        item.ImageUrl.TrimStart('\\', '/')
                    );

                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }
            }
            _unitOfWork.Product.Remove(product);
            _unitOfWork.Save();
            TempData["success"] = "Delete Successful";
            return RedirectToAction("Index");

        }

        [HttpGet]
        public IActionResult DeleteImage(int id)
        {
            var image = _unitOfWork.ProductImage.Get(x => x.Id == id);

            if (image == null)
            {
                return NotFound();
            }
            string wwwRootPath = _webHostEnvironment.WebRootPath;

            string imagePath = Path.Combine(
                wwwRootPath,
                image.ImageUrl.TrimStart('/'));

            if (System.IO.File.Exists(imagePath))
            {
                System.IO.File.Delete(imagePath);
            }

            _unitOfWork.ProductImage.Remove(image);

            _unitOfWork.Save();

            return RedirectToAction("Details", "Home", new
            {
                area = "Customer",
                productId = image.ProductId
            });
        }


    }
}
