using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mvc_App.Data;
using Mvc_App.Models;

namespace Mvc_App.Controllers
{
    public class ItemController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ItemController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            //var model = new ItemMastModel
            //{
            //    ItemList = _context.ItemMast.OrderBy(x => x.ItemId).ToList()
            //};
            return View();
        }

        [HttpPost]
        public IActionResult Index(ItemMastModel model)
        {
            if (!ModelState.IsValid)
            {
                //model.ItemList = _context.ItemMast.OrderBy(x => x.ItemId).ToList();
                return View();
            }

            _context.Database.ExecuteSqlRaw(
                "EXEC Usp_AddItem @ItemName = {0}, @HSNCode = {1}",
                model.ItemName, model.HSNCode
            );

            return RedirectToAction("Index");
        }
    }
}
