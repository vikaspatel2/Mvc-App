namespace Mvc_App.Models
{
    public class VendorIndexVM
    {
       
            public VendorMast NewVendor { get; set; } = new();
            public List<VendorMastListVM> VendorList { get; set; } = new();
        

    }
}
