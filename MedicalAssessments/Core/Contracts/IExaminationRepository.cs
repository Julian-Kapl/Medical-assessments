using Core.Entities;

namespace Core.Contracts;

using Base.Core.Contracts;
using Core.DataTransferObjects;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IExaminationRepository : IGenericRepository<Examination>
{
    Task<List<ExaminationOverviewDto>> GetAllExaminationsAsync(bool withoutFindingsOnly);
    Task<List<Examination>> GetDataStreamFromExamination(string svn);
    Task<ExaminationDetailsDto> GetExaminationAsync(int id);
}