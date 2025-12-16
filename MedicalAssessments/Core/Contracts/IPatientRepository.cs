using Base.Core.Contracts;
using Core.DataTransferObjects;
using Core.Entities;

namespace Core.Contracts;

public interface IPatientRepository : IGenericRepository<Patient>
{
    Task<List<PatientDto>> GetAllPatientsAsync(bool PatientsWithoutName);
    Task<PatientDetailsDto> GetPatientWithDetails(string svn);
    Task<Patient?> GetPatientWithSVNAsync(string svn);
}