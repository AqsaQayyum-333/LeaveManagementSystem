using LeaveManagementSystem.Data;
using LeaveManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EmployeeController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Profile()
        {
            var userId = _userManager.GetUserId(User);
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.IdentityUserId == userId);
            if (employee == null) return NotFound();
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(Employee employee)
        {
            if (!ModelState.IsValid) return View(employee);

            var existingEmployee = await _context.Employees.FirstOrDefaultAsync(e => e.EmployeeId == employee.EmployeeId);
            if (existingEmployee == null) return NotFound();

            existingEmployee.Department = employee.Department;
            existingEmployee.Designation = employee.Designation;

            _context.Update(existingEmployee);
            await _context.SaveChangesAsync();

            ViewBag.Message = "Profile updated successfully";
            return View(existingEmployee);
        }

        public IActionResult ApplyLeave() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyLeave(Leave leave)
        {
            var userId = _userManager.GetUserId(User);
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.IdentityUserId == userId);
            if (employee == null) return NotFound();

            leave.EmployeeId = employee.EmployeeId;
            leave.Status = "Pending";
            leave.CreatedDate = DateTime.Now;

            _context.Leaves.Add(leave);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyLeaves));
        }

        public async Task<IActionResult> MyLeaves()
        {
            var userId = _userManager.GetUserId(User);
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.IdentityUserId == userId);
            if (employee == null) return NotFound();

            var leaves = await _context.Leaves.Where(l => l.EmployeeId == employee.EmployeeId).ToListAsync();
            return View(leaves);
        }
    }
}
