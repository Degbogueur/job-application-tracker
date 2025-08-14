using JobApplicationTracker.Api.Extensions;
using JobApplicationTracker.Api.Models.DTOs.Company;
using JobApplicationTracker.Api.Models.Results;
using JobApplicationTracker.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobApplicationTracker.Api.Controllers;

[ApiController]
public class CompaniesController : ControllerBase
{
    private readonly ICompanyService _companyService;

    public CompaniesController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpGet(ApiEndpoints.Companies.GetAll)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParameters parameters, CancellationToken cancellation = default)
    {
        var companies = await _companyService.GetAllAsync(parameters, cancellation);
        return Ok(companies);
    }

    [HttpGet(ApiEndpoints.Companies.GetById)]
    public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken cancellation = default)
    {
        var company = await _companyService.GetByIdAsync(id, cancellation);
        if (company == null)
            return NotFound();
        return Ok(company);
    }

    [HttpGet(ApiEndpoints.Companies.GetByName)]
    public async Task<IActionResult> GetByName([FromQuery] string name, CancellationToken cancellation = default)
    {
        var company = await _companyService.GetByNameAsync(name, cancellation);
        if (company == null)
            return NotFound();
        return Ok(company);
    }

    [HttpPost(ApiEndpoints.Companies.Create)]
    public async Task<IActionResult> Create([FromBody] CreateCompanyDto dto, CancellationToken cancellation = default)
    {
        var company = await _companyService.AddAsync(dto, cancellation);
        return CreatedAtAction(nameof(GetById), new { id = company.Id }, company);
    }

    [HttpPut(ApiEndpoints.Companies.Update)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateCompanyDto dto, CancellationToken cancellation = default)
    {
        await _companyService.UpdateAsync(id, dto, cancellation);
        return NoContent();
    }

    [HttpDelete(ApiEndpoints.Companies.Delete)]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellation = default)
    {
        var isDeleted = await _companyService.DeleteAsync(id, cancellation);
        if (!isDeleted)
            return NotFound();
        return NoContent();
    }

    [HttpGet(ApiEndpoints.Companies.Search)]
    public async Task<IActionResult> SearchByName([FromQuery] string name, CancellationToken cancellation = default)
    {
        var companies = await _companyService.SearchByNameAsync(name, cancellation);
        return Ok(companies);
    }
}
