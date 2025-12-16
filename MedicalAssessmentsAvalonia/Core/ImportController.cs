using Core.Contracts;
using Core.Entities;
using Core.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class ImportController
    {
        public async static Task<Examination> ReadExaminationFromCsvAsync(string file, IUnitOfWork uow)
        {
            var lines = await File.ReadAllLinesAsync(file);
            throw new NotImplementedException();
        }

    }
}
