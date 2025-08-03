using JobApplicationTracker.Api.Extensions;
using JobApplicationTracker.Api.Models.DTOs.JobApplication;
using JobApplicationTracker.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobApplicationTracker.Api.Controllers;

[ApiController]
public class JobApplicationsController : ControllerBase
{
    private readonly IJobApplicationService _jobApplicationService;

    public JobApplicationsController(IJobApplicationService jobApplicationService)
    {
        _jobApplicationService = jobApplicationService;
    }

    [HttpGet(ApiEndpoints.JobApplications.GetAll)]
    public async Task<IActionResult> GetAll()
    {
        var jobApplications = await _jobApplicationService.GetAllAsync();
        return Ok(jobApplications);
    }

    [HttpGet(ApiEndpoints.JobApplications.GetById)]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var jobApplication = await _jobApplicationService.GetByIdAsync(id);
        if (jobApplication == null)
            return NotFound();
        return Ok(jobApplication);
    }

    [HttpPost(ApiEndpoints.JobApplications.Create)]
    public async Task<IActionResult> Create([FromBody] CreateJobApplicationDto dto)
    {
        var jobApplication = await _jobApplicationService.AddAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = jobApplication.Id }, jobApplication);
    }

    [HttpPut(ApiEndpoints.JobApplications.Update)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateJobApplicationDto dto)
    {
        await _jobApplicationService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete(ApiEndpoints.JobApplications.Delete)]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var isDeleted = await _jobApplicationService.DeleteAsync(id);
        if (!isDeleted)
            return NotFound();
        return NoContent();
    }

    [HttpGet(ApiEndpoints.JobApplications.GetByUserId)]
    public async Task<IActionResult> GetByUserId([FromQuery] string userId)
    {
        // TODO: Get userId via JWT
        var jobApplications = await _jobApplicationService.GetAllByUserIdAsync(userId);
        return Ok(jobApplications);
    }

    [HttpPost(ApiEndpoints.JobApplications.SubmitWorkflow)]
    public async Task<IActionResult> Submit([FromBody] ApplicationWorkflowDto dto)
    {
        var jobApplication = await _jobApplicationService.SubmitApplicationWorkflowAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = jobApplication.Id }, jobApplication);
    }

    [HttpPatch(ApiEndpoints.JobApplications.UpdateStatus)]
    public async Task<IActionResult> UpdateStatus([FromRoute] int id, [FromBody] UpdateApplicationStatusDto dto)
    {
        await _jobApplicationService.UpdateStatusAsync(id, dto);
        return NoContent();
    }
}
