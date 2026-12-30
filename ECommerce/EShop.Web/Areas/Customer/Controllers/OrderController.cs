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
    public class OrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        public OrderController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }
        public IActionResult Index()
        {
            var user = _userManager.GetUserId(User);
            var orders = _unitOfWork.OrderHeader.GetAll(x=>x.ApplicationUserId==user);
            return View(orders);
        }

        public IActionResult Details(int id)
        {
            var order = _unitOfWork.OrderHeader.Get(x => x.Id == id);
            if (order == null) return NotFound();

            OrderVM orderVM = new()
            {
                OrderHeader = order,
                OrderDetails = _unitOfWork.OrderDetail.GetAll(includeProperties: "Product")
                    .Where(x => x.OrderHeaderId == id)
            };
            return View(orderVM);
        }
    }
}
