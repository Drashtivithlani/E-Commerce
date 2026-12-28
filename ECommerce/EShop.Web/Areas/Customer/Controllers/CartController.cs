using EShop.DataAccess.Repository.IRepository;
using EShop.Models;
using EShop.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EShop.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    
    public class CartController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        public CartController(IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;

        }
        public IActionResult Index()
        {
            var userId = _userManager.GetUserId(User);

            var cart_items = _unitOfWork.ShoppingCart.GetAll(x=> x.ApplicationUserId== userId,includeProperties:"Product");

            CartVM cartVM = new CartVM()
            {
                ShoppingCartList = cart_items,
                OrderHeader = new OrderHeader()
            };

            foreach (var cart in cartVM.ShoppingCartList)
            {
                cart.Price = cart.Product.Price;
                cartVM.OrderHeader.OrderTotal += cart.Price * cart.Count;
            }

            return View(cartVM);
        }

      
    }
}
