using JobApplicationTracker.Api.Extensions;
using JobApplicationTracker.Api.Models.DTOs.JobOffer;
using JobApplicationTracker.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobApplicationTracker.Api.Controllers;

[ApiController]
public class JobOffersController : ControllerBase
{
    private readonly IJobOfferService _jobOfferService;

    public JobOffersController(IJobOfferService jobOfferService)
    {
        _jobOfferService = jobOfferService;
    }

    [HttpGet(ApiEndpoints.JobOffers.GetAll)]
    public async Task<IActionResult> GetAll()
    {
        var jobOffers = await _jobOfferService.GetAllAsync();
        return Ok(jobOffers);
    }

    [HttpGet(ApiEndpoints.JobOffers.GetById)]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var jobOffer = await _jobOfferService.GetByIdAsync(id);
        if (jobOffer == null)
            return NotFound();
        return Ok(jobOffer);
    }

    [HttpPost(ApiEndpoints.JobOffers.Create)]
    public async Task<IActionResult> Create([FromBody] CreateJobOfferDto dto)
    {
        var jobOffer = await _jobOfferService.AddAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = jobOffer.Id }, jobOffer);
    }

    [HttpPut(ApiEndpoints.JobOffers.Update)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateJobOfferDto dto)
    {
        await _jobOfferService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete(ApiEndpoints.JobOffers.Delete)]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var isDeleted = await _jobOfferService.DeleteAsync(id);
        if (!isDeleted)
            return NotFound();
        return NoContent();
    }

    [HttpGet(ApiEndpoints.JobOffers.FindExisting)]
    public async Task<IActionResult> FindExisting([FromBody] FindJobOfferDto dto)
    {
        var jobOffer = await _jobOfferService.FindExistingJobOfferAsync(dto.Url, dto.Title, dto.CompanyId);
        if (jobOffer == null)
            return NotFound();
        return Ok(jobOffer);
    }
}
