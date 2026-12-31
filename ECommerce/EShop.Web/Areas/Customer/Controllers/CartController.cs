using EShop.DataAccess.Repository;
using EShop.DataAccess.Repository.IRepository;
using EShop.Models;
using EShop.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EShop.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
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

            var cart_items = _unitOfWork.ShoppingCart.GetAll(x => x.ApplicationUserId == userId, includeProperties: "Product");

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

        public IActionResult Plus(int cartId)
        {
            
            var cart_item = _unitOfWork.ShoppingCart.Get(x => x.Id == cartId);
            cart_item.Count += 1;
            _unitOfWork.ShoppingCart.Update(cart_item);
            _unitOfWork.Save();

            return RedirectToAction("Index");
        }

        public IActionResult Minus(int cartId)
        {
            
            var cart_item = _unitOfWork.ShoppingCart.Get(x => x.Id == cartId);
            if (cart_item.Count <= 1)
            {
                _unitOfWork.ShoppingCart.Remove(cart_item);
                
            }
            else
            {
                cart_item.Count -= 1;
                _unitOfWork.ShoppingCart.Update(cart_item);
            }
            _unitOfWork.Save();
            var cartCount = _unitOfWork.ShoppingCart.GetAll(x => x.ApplicationUserId == cart_item.ApplicationUserId).Count();
            HttpContext.Session.SetInt32("CartCount", cartCount);
            return RedirectToAction("Index");
        }

        public IActionResult Remove(int cartId)
        {
            
            var cart_item = _unitOfWork.ShoppingCart.Get(x => x.Id == cartId);
            _unitOfWork.ShoppingCart.Remove(cart_item);
            _unitOfWork.Save();
            var cartCount = _unitOfWork.ShoppingCart.GetAll(x => x.ApplicationUserId == cart_item.ApplicationUserId).Count();

            HttpContext.Session.SetInt32("CartCount", cartCount);

            return RedirectToAction("Index");

        }

        [HttpGet]
        public IActionResult Summary()
        {
            var userId = _userManager.GetUserId(User);

            CartVM cartVM = new()
            {
                ShoppingCartList = _unitOfWork.ShoppingCart.GetAll(x => x.ApplicationUserId == userId, includeProperties: "Product"),
                OrderHeader = new()
            };

            foreach (var cart in cartVM.ShoppingCartList)
            {
                cart.Price = cart.Product.Price;
                cartVM.OrderHeader.OrderTotal += cart.Price * cart.Count;
            }

            var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();

            cartVM.OrderHeader.Name = user.Name;
            cartVM.OrderHeader.PhoneNumber = user.PhoneNumber;
            cartVM.OrderHeader.Address = user.Address;
            cartVM.OrderHeader.City = user.City;
            cartVM.OrderHeader.State = user.State;

            return View(cartVM);
        }

        [HttpPost]
        public IActionResult Summary(CartVM cartVM)
        {
            var userId = _userManager.GetUserId(User);

            var shoppingCartList = _unitOfWork.ShoppingCart.GetAll(
                                    u => u.ApplicationUserId == userId,
                                    includeProperties: "Product");

            cartVM.ShoppingCartList = shoppingCartList;

            cartVM.OrderHeader.OrderDate = DateTime.Now;

            cartVM.OrderHeader.ApplicationUserId = userId;

            cartVM.OrderHeader.OrderTotal = 0;
            foreach (var cart in shoppingCartList)
            {
                cart.Price = cart.Product.Price;
                cartVM.OrderHeader.OrderTotal += cart.Price * cart.Count;
            }

            cartVM.OrderHeader.OrderStatus = "Pending";
           
            if (!ModelState.IsValid)
            {
                return View(cartVM);
            }
            _unitOfWork.OrderHeader.Add(cartVM.OrderHeader);
            _unitOfWork.Save();


            foreach (var cart in shoppingCartList)
            {
                OrderDetail orderDetail = new()
                {
                    OrderHeaderId = cartVM.OrderHeader.Id,
                    ProductId = cart.ProductId,
                    Count = cart.Count,
                    Price = cart.Price
                };

                _unitOfWork.OrderDetail.Add(orderDetail);
            }
            _unitOfWork.Save();
            _unitOfWork.ShoppingCart.RemoveRange(shoppingCartList);
            _unitOfWork.Save();
            HttpContext.Session.SetInt32("CartCount", 0);
            return RedirectToAction("OrderConfirmation", new
            {
                id = cartVM.OrderHeader.Id
            });
        }

        public IActionResult OrderConfirmation(int id)
        {
            
            var orderHeader = _unitOfWork.OrderHeader.Get(x => x.Id == id);

            return View(orderHeader);
        }
    }
}