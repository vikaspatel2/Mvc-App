using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mvc_App.Data;
using Mvc_App.Models;

namespace Mvc_App.Controllers
{
    public class BranchController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BranchController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult Index()
        {
            var branchList = _context.Set<BranchListView>()
                .FromSqlRaw("EXEC Usp_GetBranchList")
                .AsNoTracking()
                .ToList();

            var bm = new BranchIndexViewModel
            {
                BranchList = branchList
            };

            return View(bm);
        }


        [HttpPost]
        public IActionResult Index(BranchIndexViewModel bm)
        {
            if (!ModelState.IsValid)
            {

                var branchList = _context.Set<BranchListView>()
                    .FromSqlRaw("EXEC Usp_GetBranchList")
                    .AsNoTracking()
                    .ToList();

               
                return View(bm);
            }

            var model = bm.NewBranch;

            _context.Database.ExecuteSqlRaw(
                "exec Usp_AddBranch @BranchName = {0}, @Address = {1}, @City = {2}, @State = {3}, @ZIP = {4}, @GSTIN = {5}, @ContactPerson = {6}, @Phone = {7}, @Email = {8}",
                model.BranchName, model.Address, model.City, model.State, model.ZIP,
                model.GSTIN, model.ContactPerson, model.Phone, model.Email
            );

            TempData["SuccessMessage"] = $"Branch '{model.BranchName}' added successfully!";

            return RedirectToAction("Index");
        }
    }
}
