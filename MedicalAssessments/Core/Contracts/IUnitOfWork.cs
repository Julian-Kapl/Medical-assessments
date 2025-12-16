namespace Core.Contracts;

using Base.Core.Contracts;

public interface IUnitOfWork : IBaseUnitOfWork
{
    public IPatientRepository Patients { get; }
    public IDoctorRepository Doctors { get; }
    public IExaminationRepository Examinations { get; }
}