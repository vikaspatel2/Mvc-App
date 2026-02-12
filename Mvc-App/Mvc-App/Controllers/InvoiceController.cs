using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mvc_App.Data;
using Mvc_App.Models;
using System.Data;
using System.Data.Entity;
using Microsoft.Data.SqlClient;
using Mvc_App.Helper;

namespace Mvc_App.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly InvoiceNumberService _invoiceNumberService;

        //public InvoiceController(ApplicationDbContext context, InvoiceNumberService invoiceNumberService) => _context = context; 
        public InvoiceController(ApplicationDbContext context, InvoiceNumberService invoiceNumberService)
        {
            _context = context;
            _invoiceNumberService = invoiceNumberService;
        }


        [HttpGet]
        public IActionResult Create()
        {
            var vm = GetInvoiceDropdownsFromSP();
            vm.Items.Add(new InvoiceItemViewModel());

            vm.InvoiceDate = DateTime.Today;
            vm.InvoiceNo = _invoiceNumberService.Generate(vm.InvoiceDate);

            vm.InvoiceList = _context.InvoiceList.FromSqlRaw("EXEC Usp_GetInvoiceList").ToList();

            return View(vm);
            //var vm = GetInvoiceDropdownsFromSP();
            //vm.Items.Add(new InvoiceItemViewModel());
            //return View(vm);
        }

        [HttpPost]
        public IActionResult Create(InvoiceCreateViewModel model)
        {
            model.Vendors = new List<SelectListItem>();
            model.Branches = new List<SelectListItem>();
            model.AvailableItems = new List<SelectListItem>();
            if (!ModelState.IsValid)
            {
                var dropdownVm = GetInvoiceDropdownsFromSP();
                model.Vendors = dropdownVm.Vendors;
                model.Branches = dropdownVm.Branches;
                model.AvailableItems = dropdownVm.AvailableItems;
                return View(model);
                //var errors = ModelState
                //.Where(x => x.Value.Errors.Count > 0)
                //.Select(x => new { x.Key, x.Value.Errors })
                //.ToList();


                //model.Vendors = _context.Vendor.Select(x => new SelectListItem
                //{
                //    Value = x.slno.ToString(),
                //    Text = x.CompanyName
                //}).ToList();
                //model.Branches = _context.BranchMast.Select(x => new SelectListItem
                //{
                //    Value = x.slno.ToString(),
                //    Text = x.BranchName
                //}).ToList();
                //model.AvailableItems = _context.ItemMast.Select(x => new SelectListItem
                //{
                //    Value = x.ItemId.ToString(),
                //    Text = x.ItemName
                //}).ToList();
                //return View(model);
            }

           
            var detailTable = new DataTable();
            detailTable.Columns.Add("Item", typeof(string));
            detailTable.Columns.Add("HSNCode", typeof(string));
            detailTable.Columns.Add("Quantity", typeof(decimal));
            detailTable.Columns.Add("TaxType", typeof(string));
            detailTable.Columns.Add("TaxPer", typeof(decimal));
            detailTable.Columns.Add("Rate", typeof(decimal));
            detailTable.Columns.Add("Amount", typeof(decimal));
            detailTable.Columns.Add("Discount", typeof(decimal));

            detailTable.Columns.Add("CGSTPercent", typeof(decimal));
            detailTable.Columns.Add("CGSTAmount", typeof(decimal));
            detailTable.Columns.Add("SGSTPercent", typeof(decimal));
            detailTable.Columns.Add("SGSTAmount", typeof(decimal));
            detailTable.Columns.Add("IGSTPercent", typeof(decimal));
            detailTable.Columns.Add("IGSTAmount", typeof(decimal));
            detailTable.Columns.Add("TaxAmount", typeof(decimal));

            detailTable.Columns.Add("createuid", typeof(int));
            detailTable.Columns.Add("createdt", typeof(DateTime));
            detailTable.Columns.Add("lmodifyby", typeof(int));
            detailTable.Columns.Add("lmodifydt", typeof(DateTime));
            detailTable.Columns.Add("deluid", typeof(int));
            detailTable.Columns.Add("deldt", typeof(DateTime));




            foreach (var item in model.Items)
            {


                detailTable.Rows.Add(
                             item.Item,
                             item.HSNCode,
                             item.Quantity,
                             item.TaxType ?? "",
                             item.TaxPer ?? 0,
                             item.Rate,
                             item.Amount,
                             item.Discount ?? 0,

                             item.CGSTPercent,
                             item.CGSTAmount,
                             item.SGSTPercent,
                             item.SGSTAmount,
                             item.IGSTPercent,
                             item.IGSTAmount,
                             item.TaxAmount,

                             -1,DateTime.Now,DBNull.Value,DBNull.Value,DBNull.Value,DBNull.Value

     
                );
            }

            var vendorIdParam = new SqlParameter("@VendorId", model.SelectedVendorId);
            var branchIdParam = new SqlParameter("@BranchId", model.SelectedBranchId);
            var invoiceNoParam = new SqlParameter("@InvoiceNo", model.InvoiceNo ?? "");
            var invoiceDateParam = new SqlParameter("@InvoiceDate", model.InvoiceDate);
            var createuidParam = new SqlParameter("@createuid", -1);
            var createdtParam = new SqlParameter("@createdt", DateTime.Now);
            var lmodifybyParam = new SqlParameter("@lmodifyby", DBNull.Value);
            var lmodifydtParam = new SqlParameter("@lmodifydt", DBNull.Value);
            var deluidParam = new SqlParameter("@deluid", DBNull.Value);
            var deldtParam = new SqlParameter("@deldt", DBNull.Value);
            var childParam = new SqlParameter("@Children", detailTable)
            {
                SqlDbType = SqlDbType.Structured,
                TypeName = "InvoiceChildType"
            };

            int newInvoiceId = 0;
            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = "Usp_AddInvoiceFull";
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(vendorIdParam);
                command.Parameters.Add(branchIdParam);
                command.Parameters.Add(invoiceNoParam);
                command.Parameters.Add(invoiceDateParam);
                command.Parameters.Add(createuidParam);
                command.Parameters.Add(createdtParam);
                command.Parameters.Add(lmodifybyParam);
                command.Parameters.Add(lmodifydtParam);
                command.Parameters.Add(deluidParam);
                command.Parameters.Add(deldtParam);
                command.Parameters.Add(childParam);

                _context.Database.OpenConnection();
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        newInvoiceId = reader.GetInt32(0);
                }
                _context.Database.CloseConnection();
            }
            TempData["SuccessMessage"] = "Invoice saved successfully.";

            return RedirectToAction("Create");

        }
        public InvoiceCreateViewModel GetInvoiceDropdownsFromSP()
        {
            var vm = new InvoiceCreateViewModel();

            string connectionString = _context.Database.GetDbConnection().ConnectionString;

            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("Usp_GetDropDownData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (var da = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    da.Fill(ds);

                     vm.Vendors = ds.Tables[0].AsEnumerable()
                        .Select(row => new SelectListItem
                        {
                            Value = row["slno"].ToString(),
                            Text = row["CompanyName"].ToString()
                        }).ToList();

                     vm.Branches = ds.Tables[1].AsEnumerable()
                        .Select(row => new SelectListItem
                        {
                            Value = row["slno"].ToString(),
                            Text = row["BranchName"].ToString()
                        }).ToList();

                    
                }
            }
            return vm;
        }

        //public IActionResult Print(int invoiceId = 1)
        //{
        //    var invoice = _context.InvoiceHead.FirstOrDefault(x => x.InvoiceId == invoiceId);
        //    if (invoice == null)
        //        return NotFound();

        //    var branch = _context.BranchMast.FirstOrDefault(x => x.slno == invoice.BranchId);
        //    var vendor = _context.Vendor.FirstOrDefault(x => x.slno == invoice.VendorId);


        //    var items = _context.InvoiceChild
        //        .Where(d => d.InvoiceId == invoiceId)
        //        .Select(d => new InvoicePrintItemViewModel
        //        {
        //            SlNo = d.InvoiceDetailId,
        //            Description = d.Item,
        //            HSNCode = d.HSNCode,
        //            Quantity = d.Quantity,
        //            Rate = d.Rate,

        //            Taxper = d.TaxPer ?? 0,
        //            Discount = d.Discount ?? 0,


        //            Amount = d.Amount,


        //            CGSTPercent = (d.TaxPer ?? 0) / 2,
        //            SGSTPercent = (d.TaxPer ?? 0) / 2,

        //            CGSTAmount = d.Amount * ((d.TaxPer ?? 0) / 2 / 100),
        //            SGSTAmount = d.Amount * ((d.TaxPer ?? 0) / 2 / 100)
        //        })
        //        .ToList();

        //    var printVm = new InvoicePrintViewModel
        //    {
        //        // Seller
        //        SellerName = branch?.BranchName ?? "",
        //        SellerAddress = branch?.Address ?? "",
        //        SellerGSTIN = branch?.GSTIN ?? "",
        //        SellerStateName = branch?.State ?? "",
        //        //SellerStateCode = branch?.StateCode ?? "",

        //        // Buyer
        //        BuyerName = vendor?.CompanyName ?? "",
        //     //   BuyerAddress = vendor?.Address ?? "",
        //        BuyerGSTIN = vendor?.GSTIN ?? "",
        //        BuyerStateName = vendor?.State ?? "",
        //        //BuyerStateCode = vendor?.StateCode ?? "",

        //        InvoiceNo = invoice.InvoiceNo,
        //        InvoiceDate = invoice.InvoiceDate,

        //        Items = items,

        //        // ✅ Totals
        //        TotalQuantity = items.Sum(x => x.Quantity),
        //        TotalAmount = items.Sum(x => x.Amount),
        //        TotalCGST = items.Sum(x => x.CGSTAmount),
        //        TotalSGST = items.Sum(x => x.SGSTAmount),
        //        TotalTax = items.Sum(x => x.CGSTAmount + x.SGSTAmount),

        //        // (Optional – enable if helper exists)
        //        //AmountInWords = NumberToWordsHelper.ToWords(
        //        //    items.Sum(x => x.Amount + x.CGSTAmount + x.SGSTAmount)
        //        //) + " Only",

        //        //TaxAmountInWords = NumberToWordsHelper.ToWords(
        //        //    items.Sum(x => x.CGSTAmount + x.SGSTAmount)
        //        //) + " Only",

        //        Declaration = "We declare that this invoice shows the actual price..."
        //    };

        //    return View(printVm);
        //}

        public IActionResult Print(int invoiceId = 1)
        {
            var invoice = _context.InvoiceHead.FirstOrDefault(x => x.InvoiceId == invoiceId);
            if (invoice == null)
                return NotFound();

            var branch = _context.BranchMast.FirstOrDefault(x => x.slno == invoice.BranchId);
            var vendor = _context.Vendor.FirstOrDefault(x => x.slno == invoice.VendorId);

            var items = _context.InvoiceChild
                .Where(d => d.InvoiceId == invoiceId)
                .Select(d => new InvoicePrintItemViewModel
                {
                    SlNo = d.InvoiceDetailId,
                    Description = d.Item,
                    HSNCode = d.HSNCode,
                    Quantity = d.Quantity,
                    Rate = d.Rate,
                    Taxper = d.TaxPer ?? 0,
                    Discount = d.Discount ?? 0,
                    Amount = d.Amount,
                    CGSTPercent = d.CGSTPercent,
                    SGSTPercent = d.SGSTPercent,
                    CGSTAmount = d.CGSTAmount,
                    SGSTAmount = d.SGSTAmount,
                    IGSTPercent = d.IGSTPercent,
                    IGSTAmount = d.IGSTAmount,
                    TaxType = d.TaxType
                })
                .ToList();

            var printVm = new InvoicePrintViewModel
            {
                // Seller
                SellerName = branch?.BranchName ?? "",
                SellerAddress = branch?.Address ?? "",
                SellerGSTIN = branch?.GSTIN ?? "",
                SellerStateName = branch?.State ?? "",
                //SellerStateCode = branch?.StateCode ?? "",

                // Buyer
                BuyerName = vendor?.CompanyName ?? "",
                //BuyerAddress = vendor?.Address ?? "",
                BuyerGSTIN = vendor?.GSTIN ?? "",
                BuyerStateName = vendor?.State ?? "",
                //BuyerStateCode = vendor?.StateCode ?? "",

                InvoiceNo = invoice.InvoiceNo,
                InvoiceDate = invoice.InvoiceDate,
                Items = items,

                TotalQuantity = items.Sum(x => x.Quantity),
                TotalAmount = items.Sum(x => x.Amount),
                TotalCGST = items.Sum(x => x.CGSTAmount),
                TotalSGST = items.Sum(x => x.SGSTAmount),
                TotalTax = items.Sum(x => x.CGSTAmount + x.SGSTAmount + x.IGSTAmount),

                //AmountInWords = NumberToWordsHelper.ToWords(items.Sum(x => x.Amount)) + " Only",
                //TaxAmountInWords = NumberToWordsHelper.ToWords(items.Sum(x => x.CGSTAmount + x.SGSTAmount + x.IGSTAmount)) + " Only",

                Declaration = "We declare that this invoice shows the actual price..."
            };

            return View(printVm);
        }

    }
}
