using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CompanyEikTransfer.Models;

namespace CompanyEikTransfer.Services
{
    public class ExcelService
    {
        public ExcelService()
        {
        }

        public Task<List<CompanyRecord>> ReadAsync(Stream stream)
        {
            throw new NotImplementedException();
        }
    }
}
