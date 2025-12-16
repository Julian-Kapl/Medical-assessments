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
        //SensorName;Values
        //Left;0,0,0,0.1,0.2,0,0.25,0.3,0.4,0.3,0.1,0
        //Right;0
        //Right;0.2
        //Right;0.4
        //Right;0.3
        //Right;0.1
        //Right;0

        public async static Task<Examination> ReadExaminationFromCsvAsync(string file, IUnitOfWork uow)
        {
            var lines = await File.ReadAllLinesAsync(file);

            var fileParts = file.Split("_");
            var filePartsForSVN = fileParts[0].Split("\\");
            var svn = filePartsForSVN[filePartsForSVN.Length - 1];
            var patient = await uow.Patients.GetPatientWithSVNAsync(svn);
            if(patient == null)
            {
                var newPatient = new Patient { SSID = svn };
                await uow.Patients.AddAsync(newPatient);
                await uow.SaveChangesAsync();
                patient = newPatient;
            }

            var filePartsForDate = fileParts[1].Split(".");
            var examinationDate = DateTime.ParseExact(filePartsForDate[0],"yyyyMMdd-HHmm",CultureInfo.InvariantCulture);

            var datastreams = lines
                .Skip(1)
                .Select(d => d.Split(";"))
                .Select(x => new
                {
                    SensorName = x[0],
                    Values = Extensions.DataStreamExtensions.ParseToDecimalList(x[1], ' ', ';',',')
                })
                .GroupBy(s => s.SensorName)
                .Select(group => new DataStream
                {
                    SensorName = group.Key,
                    Values = Extensions.DataStreamExtensions.ToValuesString(group.SelectMany(v => v.Values))
                }).ToList();
            var examination = new Examination
            {
                Patient = patient,
                ExaminationDate = examinationDate,
                DataStreams = datastreams
            };
            return examination;
        }

    }
}
