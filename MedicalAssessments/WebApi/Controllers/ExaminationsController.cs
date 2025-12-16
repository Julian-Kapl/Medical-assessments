using Core.Contracts;
using Core.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MedicalAssessmentsWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExaminationsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        public ExaminationsController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [HttpGet]
        public async Task<ActionResult> GetExaminationsAsync(bool withoutFindingsOnly = false)
        {
            var examinations = await _uow.Examinations.GetAllExaminationsAsync(withoutFindingsOnly);
            return Ok(examinations);
        }


        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetAsync(int id)
        {
            var examination = await _uow.Examinations.GetExaminationAsync(id);
            if(examination == null)
            {
                return NotFound();
            }
            return Ok(examination);
        }

        public record UpdateExaminationDto(int Id, string Findings, int DoctorId);

        [HttpPatch("{id:int}")]
        public async Task<ActionResult> UpdateExaminationAsync(int id, [FromBody] UpdateExaminationDto updateExaminationDto)
        {
            var examination = await _uow.Examinations.GetByIdAsync(id);
            if(examination == null)
            {
                return NotFound();
            }
            examination.DoctorId = updateExaminationDto.DoctorId;
            examination.MedicalFindings = updateExaminationDto.Findings;
            examination.MedicalFindingsDate = DateTime.Now;
            await _uow.SaveChangesAsync();
            return NoContent();
        }

    }
}
