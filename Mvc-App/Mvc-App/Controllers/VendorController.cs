using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mvc_App.Data;
using Mvc_App.Helper;
using Mvc_App.Models;

namespace Mvc_App.Controllers
{
    public class VendorController : Controller
    {
        private readonly ApplicationDbContext _context;


        public VendorController(ApplicationDbContext context)
        {
            _context = context;
        }

        //[HttpGet]
        //public IActionResult Index() => View();

        [HttpGet]
        public IActionResult Index()
        {
            var vendorList = _context.Set<VendorMastListVM>()
                .FromSqlRaw("EXEC Usp_GetVendorList")
                .AsNoTracking()
                .ToList();

            var vm = new VendorIndexVM
            {
                VendorList = vendorList
            };

            return View(vm);
        }



        //    [HttpPost]
        //    public IActionResult Index(VendorMast model)
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            return View(model);
        //        }

        //        //var vendor = model.NewVendor;
        //        _context.Database.ExecuteSqlRaw(
        //            "exec Usp_AddVendor @CompanyName = {0}, @Email = {1}, @GSTIN = {2}, @Phone = {3}, @Street = {4}, @Street2 = {5}, @City = {6}, @ZIP = {7}, @State = {8}, @Country = {9}",
        //            model.CompanyName,
        //            model.Email,
        //            model.GSTIN,
        //            model.Phone,
        //            model.Street,
        //            model.Street2,
        //            model.City,
        //            model.ZIP,
        //            model.State,
        //            model.Country
        //        );

        //        TempData["SuccessMessage"] = "Vendor '" + model.CompanyName + "' has been added successfully!";


        //        return RedirectToAction("Index");
        //    }
        //}

        [HttpPost]
        public IActionResult Index(VendorIndexVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm.VendorList = _context.Set<VendorMastListVM>()
                    .FromSqlRaw("EXEC Usp_GetVendorList")
                    .AsNoTracking()
                    .ToList();

                return View(vm);
            }

            var model = vm.NewVendor;

            _context.Database.ExecuteSqlRaw(
                "EXEC Usp_AddVendor @CompanyName={0}, @Email={1}, @GSTIN={2}, @Phone={3}, @Street={4}, @Street2={5}, @City={6}, @ZIP={7}, @State={8}, @Country={9}",
                model.CompanyName,
                model.Email,
                model.GSTIN,
                model.Phone,
                model.Street,
                model.Street2,
                model.City,
                model.ZIP,
                model.State,
                model.Country
            );

            TempData["SuccessMessage"] = $"Vendor '{model.CompanyName}' added successfully!";

            return RedirectToAction("Index");
        }
    }
  }
            