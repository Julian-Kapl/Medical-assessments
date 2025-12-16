using Base.Persistence;

using Core.Contracts;
using Core.Entities;

namespace Persistence;

using System.Collections.Generic;
using System.Threading.Tasks;
using Core.DataTransferObjects;
using Microsoft.EntityFrameworkCore;

public class ExaminationRepository : GenericRepository<Examination>, IExaminationRepository
{
    private readonly ApplicationDbContext _dbContext;
    public ExaminationRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<ExaminationOverviewDto>> GetAllExaminationsAsync(bool withoutFindingsOnly)
    {
        var query = _dbContext.Examinations
            .AsQueryable();
        if(!withoutFindingsOnly)
        {
            query = query.Where(e => e.MedicalFindings == null);
        }
        var examinations = await query.
            Select(e => new ExaminationOverviewDto
            {
                Id = e.Id,
                Ssid = e.Patient!.SSID,
                FirstName = e.Patient.FirstName,
                LastName = e.Patient.LastName,
                DoctorId = e.DoctorId,
                ExaminationDate = e.ExaminationDate,
                Findings = e.MedicalFindings,
                FindingsDate = e.MedicalFindingsDate,
            }).ToListAsync();
        return examinations;
    }

    public async Task<List<Examination>> GetDataStreamFromExamination(string svn)
    {
        return await _dbContext.Examinations
            .Where(e => e.Patient!.SSID == svn)
            .Include(e => e.DataStreams)
            .ToListAsync();
    }

    public async Task<ExaminationDetailsDto> GetExaminationAsync(int id)
    {
        var entity = await _dbContext.Examinations
            .Where(e => e.Id == id)
            .Include(e => e.DataStreams)
            .Include(e => e.Patient)
            .SingleAsync();
        var examination = new ExaminationDetailsDto
        {
            Ssid = entity.Patient!.SSID,
            FirstName = entity.Patient.FirstName,
            LastName = entity.Patient.LastName,
            DoctorId = entity.DoctorId,
            ExaminationDate = entity.ExaminationDate,
            Findings = entity.MedicalFindings,
            FindingsDate = entity.MedicalFindingsDate,
            DataStreams = entity.DataStreams
                .Select(d => new DataStreamDto
                {
                    Name = d.SensorName,
                    Values = d.Values,
                    Top = Core.Extensions.DataStreamExtensions.ParseToDecimalList(d.Values, ';').Min(),
                    Bottom = Core.Extensions.DataStreamExtensions.ParseToDecimalList(d.Values, ';').Max(),
                    Width = Core.Extensions.DataStreamExtensions.ParseToDecimalList(d.Values, ';').Count,
                    Height = Core.Extensions.DataStreamExtensions.ParseToDecimalList(d.Values, ';').Max() - Core.Extensions.DataStreamExtensions.ParseToDecimalList(d.Values, ';').Min(),

                }).ToList()
        };
        return examination;
    }
}