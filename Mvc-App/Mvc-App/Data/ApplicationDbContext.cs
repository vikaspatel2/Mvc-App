using Microsoft.EntityFrameworkCore;
using Mvc_App.Models;

namespace Mvc_App.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Register>().ToTable("UserMast", "dbo");
            modelBuilder.Entity<UserSignInResult>().HasNoKey();
            modelBuilder.Entity<ProcResult>().HasNoKey();

            modelBuilder.Entity<VendorMast>().ToTable("VendorMast", "dbo");
            modelBuilder.Entity<BranchMast>().ToTable("BranchMast", "dbo");
            modelBuilder.Entity<ItemMastModel>().ToTable("ItemMast", "dbo");
            modelBuilder.Entity<InvoiceListVM>().HasNoKey();

            modelBuilder.Entity<VendorMastListVM>().HasNoKey();
            modelBuilder.Entity<BranchListView>().HasNoKey();

        }

        public DbSet<Register> Registers { get; set; }
        public DbSet<VendorMast> Vendor { get; set; }
        public DbSet<BranchMast> BranchMast { get; set; }
        public DbSet<ItemMastModel> ItemMast { get; set; }
        public DbSet<InvoiceHead> InvoiceHead { get; set; }
        public DbSet<InvoiceChild> InvoiceChild { get; set; }
        public DbSet<InvoiceListVM> InvoiceList { get; set; }
        public DbSet<VendorMastListVM> VendorMastListVM { get; set; }
        public DbSet<BranchListView> BranchListView { get; set; }



    }
}
