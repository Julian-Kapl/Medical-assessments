using Core.Contracts;
using Core.Entities;

namespace Persistence;

using Base.Persistence;
using Core.DataTransferObjects;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

public class PatientRepository : GenericRepository<Patient>, IPatientRepository
{
    private readonly ApplicationDbContext _dbContext;
    public PatientRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<PatientDto>> GetAllPatientsAsync(bool PatientsWithoutName)
    {
        var query = _dbContext.Patients
            //.Include(e => e.Examinations)
            .AsQueryable();
        if(PatientsWithoutName )
        {
            query = query.Where(p => string.IsNullOrEmpty(p.FirstName) && string.IsNullOrEmpty(p.LastName));
        }
        var patients = await query
        .Select(p => new PatientDto
        {
            FirstName = p.FirstName,
            LastName = p.LastName,
            SVN = p.SSID,
            MedicalCounts = p.Examinations!.Count(),
            MedicalDateTime = p.Examinations!.OrderBy(e => e.ExaminationDate).Select(e => e.ExaminationDate).Last()
            }).ToListAsync();
        
        return patients;
    }

    public async Task<PatientDetailsDto> GetPatientWithDetails(string svn)
    {
        return await _dbContext.Patients
             .Where(p => p.SSID == svn)
             .Include(p => p.Examinations)
             .Include(p => p.Examinations)
             .Select(p => new PatientDetailsDto
             {
                 SVN = p.SSID,
                 FirstName = p.FirstName,
                 LastName = p.LastName,
                 Examinations = p.Examinations!.Select(e => new ExaminationDto
                 {
                     MedicalFindings = e.MedicalFindings,
                     MedicalFindingsDate = e.MedicalFindingsDate,
                     ExaminationDate = e.ExaminationDate,
                     DataStreams = e.DataStreams
                 }).ToList()

             }).SingleAsync();
    }

    public async Task<Patient?> GetPatientWithSVNAsync(string svn)
    {
        var patient = await _dbContext.Patients
            .Where(p => p.SSID == svn)
            .SingleOrDefaultAsync();
        return patient;
    }
}