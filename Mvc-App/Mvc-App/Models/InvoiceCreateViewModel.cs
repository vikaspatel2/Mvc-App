using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mvc_App.Models
{
    public class InvoiceCreateViewModel
    {
        public int SelectedVendorId { get; set; }
        public int SelectedBranchId { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }

        [BindNever]
        public List<SelectListItem> Vendors { get; set; }
        [BindNever]
        public List<SelectListItem> Branches { get; set; }

        public List<InvoiceItemViewModel> Items { get; set; } = new List<InvoiceItemViewModel>();
        [BindNever]
        public List<SelectListItem> AvailableItems { get; set; }

        public List<InvoiceListVM> InvoiceList { get; set; } = new();

        public InvoiceCreateViewModel()
        {
            Vendors = new List<SelectListItem>();
            Branches = new List<SelectListItem>();
            AvailableItems = new List<SelectListItem>();
            InvoiceList = new List<InvoiceListVM>();
        }

        public int? VendorId { get; set; }
        public int? BranchId { get; set; }
        public int? ItemId { get; set; }
        public int? InvoiceId { get; set; }
    }

    public class InvoiceListVM
    {
        public int InvoiceId { get; set; }
        public string InvoiceNo { get; set; }
        public string VendorName { get; set; }
        public string BranchName { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class InvoiceItemViewModel
    {
        //public int SelectedItemId { get; set; }
        public string Item { get; set; }
        public string Description { get; set; }
        public string HSNCode { get; set; }
        public decimal Quantity { get; set; }
        public string TaxType { get; set; }
        public decimal? TaxPer { get; set; }
        public decimal Rate { get; set; }
        public decimal? Discount { get; set; }
        public decimal CGSTPercent { get; set; }
        public decimal CGSTAmount { get; set; }
        public decimal SGSTPercent { get; set; }
        public decimal SGSTAmount { get; set; }
        public decimal IGSTPercent { get; set; }
        public decimal IGSTAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal Amount { get; set; }
    }

    public class InvoicePrintViewModel
    {
        public string SellerName { get; set; }
        public string SellerAddress { get; set; }
        public string SellerGSTIN { get; set; }
        public string SellerStateName { get; set; }
        public string SellerStateCode { get; set; }
        public string BuyerName { get; set; }
        public string BuyerAddress { get; set; }
        public string BuyerGSTIN { get; set; }
        public string BuyerStateName { get; set; }
        public string BuyerStateCode { get; set; }

        // Invoice Header
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string DeliveryNote { get; set; }
        public string ModeOfPayment { get; set; }
        public string ReferenceNo { get; set; }
        public string BuyerOrderNo { get; set; }
        public string DispatchDocNo { get; set; }
        public string DeliveryNoteDate { get; set; }
        public string DispatchedThrough { get; set; }
        public string Destination { get; set; }
        public string TermsOfDelivery { get; set; }
        public List<InvoicePrintItemViewModel> Items { get; set; } = new List<InvoicePrintItemViewModel>();
        public decimal TotalQuantity { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalCGST { get; set; }
        public decimal TotalSGST { get; set; }
        public decimal TotalTax { get; set; }
        public string AmountInWords { get; set; }
        public string TaxAmountInWords { get; set; }
        public string Declaration { get; set; }
        public string AuthorisedSignatory { get; set; }
        public string TaxType { get; set; }
    }

    public class InvoicePrintItemViewModel
    {
        public int SlNo { get; set; }
        public string Description { get; set; }
        public string HSNCode { get; set; }
        public decimal Quantity { get; set; }
        public string Item { get; set; }
        public decimal Rate { get; set; }
        public decimal Taxper { get; set; }
        public string TaxType { get; set; }
        public decimal Discount { get; set; }
        public decimal Amount { get; set; }
        public decimal CGSTPercent { get; set; }
        public decimal CGSTAmount { get; set; }
        public decimal SGSTPercent { get; set; }
        public decimal SGSTAmount { get; set; }
        public decimal IGSTPercent { get; set; }
        public decimal IGSTAmount { get; set; }
        public decimal TaxAmount { get; set; }

    }

    // InvoiceHead.cs
    public class InvoiceHead
    {
        [Key]
        [Column("InvoiceId")]
        public int InvoiceId { get; set; }
        public int VendorId { get; set; }
        public int BranchId { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int? createuid { get; set; }
        public DateTime? createdt { get; set; }
        public int? lmodifyby { get; set; }
        public DateTime? lmodifydt { get; set; }
        public int? deluid { get; set; }
        public DateTime? deldt { get; set; }
     
    }

    // InvoiceChild.cs
    public class InvoiceChild
    {
        [Key]
        [Column("InvoiceDetailId")]
        public int InvoiceDetailId { get; set; }
        public int InvoiceId { get; set; }
        public string Item{ get; set; }
        public string HSNCode { get; set; }
        public decimal Quantity { get; set; }
        public string TaxType { get; set; }
        public decimal? TaxPer { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
        public int? createuid { get; set; }
        public DateTime? createdt { get; set; }
        public int? lmodifyby { get; set; }
        public DateTime? lmodifydt { get; set; }
        public int? deluid { get; set; }
        public DateTime? deldt { get; set; }

        public decimal CGSTPercent { get; set; }
        public decimal CGSTAmount { get; set; }
        public decimal SGSTPercent { get; set; }
        public decimal SGSTAmount { get; set; }
        public decimal IGSTPercent { get; set; }
        public decimal IGSTAmount { get; set; }

        public decimal TaxAmount { get; set; }
        public int? Discount { get; internal set; }
    }
}
