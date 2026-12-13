
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkSync.Models;
using WorkSync.Services;

namespace WorkSync.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly LeaveRequestStore _leaveRequestStore;

        public EmployeeController(LeaveRequestStore leaveRequestStore)
        {
            _leaveRequestStore = leaveRequestStore;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult MyRequests()
        {
            string employeeId = User.Identity?.Name ?? "";

            var requests = _leaveRequestStore.GetByEmployee(employeeId);

            return View(requests);
        }

        [HttpGet]
        public IActionResult ApplyLeave()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApplyLeave(LeaveRequest request)
        {
            if (request.EndDate.Date < request.StartDate.Date)
            {
                ModelState.AddModelError(
                    nameof(request.EndDate),
                    "End date cannot be earlier than start date."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(request);
            }

            request.EmployeeId = User.Identity?.Name ?? "";
            request.FiledDate = DateTime.Now;
            request.Status = "Pending";

            _leaveRequestStore.Add(request);

            TempData["SuccessMessage"] =
                "Your leave request has been submitted successfully!";

            return RedirectToAction(nameof(MyRequests));
        }

        public IActionResult ApplyOvertime()
        {
            return View();
        }

        public IActionResult ApplyUndertime()
        {
            return View();
        }
    }
}
