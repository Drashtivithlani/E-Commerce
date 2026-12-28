using System.Diagnostics;
using EShop.DataAccess.Repository.IRepository;
using EShop.Models;
using EShop.Models.ViewModels;
using EShop.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EShop.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        public HomeController(IUnitOfWork unitOfWork,UserManager<ApplicationUser> userManager)

        {
            _unitOfWork = unitOfWork;
            _userManager = userManager; 
        }
        public IActionResult Index()
        {
            var products = _unitOfWork.Product.GetAll(includeProperties: "Category");
            return View(products);
        }

        public IActionResult Details(int Id)
        {
            var product = _unitOfWork.Product.Get(x=>x.Id==Id, includeProperties: "Category");

            if(product==null)
            {
                return NotFound();
            }
            ShoppingCart cart = new()
            {
                Product = product,
                ProductId = product.Id,
                Count = 1,
               
            };
            return View(cart);
        }
    

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
