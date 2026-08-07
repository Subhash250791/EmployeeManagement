using EmployeeManagement.Services.Interfaces;
using EmployeeManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(EmployeeVM model)
        {
            if (ModelState.IsValid)
            {
                bool result = _employeeService.SaveEmployee(model);

                if (result)
                {
                    TempData["Success"] = "Employee Saved Successfully";
                    return RedirectToAction("Index");
                }
            }

            return View(model);
        }
        public IActionResult Index()
        {
            var employees = _employeeService.GetEmployees();

            return View(employees);
        }
    }
}
