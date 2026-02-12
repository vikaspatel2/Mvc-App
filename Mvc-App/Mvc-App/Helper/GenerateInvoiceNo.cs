using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Mvc_App.Data;
using System.Data;

namespace Mvc_App.Helper
{
    public class InvoiceNumberService
    {
        private readonly ApplicationDbContext _context;

        public InvoiceNumberService(ApplicationDbContext context)
        {
            _context = context;
        }

        public string Generate(DateTime invoiceDate)
        {
            var invoiceDateParam = new SqlParameter("@InvoiceDate", invoiceDate);

            var invoiceNoParam = new SqlParameter
            {
                ParameterName = "@InvoiceNo",
                SqlDbType = SqlDbType.VarChar,
                Size = 30,
                Direction = ParameterDirection.Output
            };

            _context.Database.ExecuteSqlRaw(
                "exec Usp_GenerateInvoiceNo @InvoiceDate, @InvoiceNo OUTPUT",
                invoiceDateParam,
                invoiceNoParam
            );

            return invoiceNoParam.Value?.ToString() ?? string.Empty;
        }
    }
}
