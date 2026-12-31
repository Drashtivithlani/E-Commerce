using EShop.DataAccess.Repository.IRepository;
using EShop.Models;
using EShop.Models.ViewModels;
using EShop.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class OrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public OrderController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            var orders = _unitOfWork.OrderHeader.GetAll();
            return View(orders);
        }

      
        public IActionResult Details(int id)
        {
            var order = _unitOfWork.OrderHeader.Get(x => x.Id == id);
            if (order == null) return NotFound();

            OrderVM orderVM = new()
            {
                OrderHeader = order,
                OrderDetails = _unitOfWork.OrderDetail.GetAll(includeProperties:"Product")
                    .Where(x => x.OrderHeaderId == id)
            };
            return View(orderVM);
        }

        
        [HttpPost]
        public IActionResult UpdateStatus(int id)
        {
            var order = _unitOfWork.OrderHeader.Get(x => x.Id == id);
            if (order == null) return NotFound();

            if (order.OrderStatus == SD.StatusPending)
                order.OrderStatus = SD.StatusApproved;
            else if (order.OrderStatus == SD.StatusApproved)
                order.OrderStatus = SD.StatusProcessing;
            else if (order.OrderStatus == SD.StatusProcessing)
            {
                order.OrderStatus = SD.StatusShipped;
                order.ShippingDate = DateTime.Now;
            }
            else
                return RedirectToAction(nameof(Details), new { id });

            _unitOfWork.OrderHeader.Update(order);
            _unitOfWork.Save();
            TempData["success"] = "Order status updated";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        
        public IActionResult Cancel(int id)
        {
            var order = _unitOfWork.OrderHeader.Get(x => x.Id == id);
            if (order == null) return NotFound();

            if (order.OrderStatus != SD.StatusShipped && order.OrderStatus != SD.StatusCancelled)
            {
                order.OrderStatus = SD.StatusCancelled;
                _unitOfWork.OrderHeader.Update(order);
                _unitOfWork.Save();
                TempData["success"] = "Order cancelled";
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
