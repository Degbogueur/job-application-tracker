using JobApplicationTracker.Api.Extensions;
using JobApplicationTracker.Api.Models.DTOs.Company;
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
    public async Task<IActionResult> GetAll([FromQuery] string? name = null)
    {
        if (!string.IsNullOrEmpty(name))
        {
            var company = await _companyService.GetByNameAsync(name);
            if (company == null)
                return NotFound();
            return Ok(company);
        }
        var companies = await _companyService.GetAllAsync();
        return Ok(companies);
    }

    [HttpGet(ApiEndpoints.Companies.GetById)]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var company = await _companyService.GetByIdAsync(id);
        if (company == null)
            return NotFound();
        return Ok(company);
    }

    [HttpPost(ApiEndpoints.Companies.Create)]
    public async Task<IActionResult> Create([FromBody] CreateCompanyDto dto)
    {
        var company = await _companyService.AddAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = company.Id }, company);
    }

    [HttpPut(ApiEndpoints.Companies.Update)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateCompanyDto dto)
    {
        await _companyService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete(ApiEndpoints.Companies.Delete)]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var isDeleted = await _companyService.DeleteAsync(id);
        if (!isDeleted)
            return NotFound();
        return NoContent();
    }

    [HttpGet(ApiEndpoints.Companies.Search)]
    public async Task<IActionResult> SearchByName([FromQuery] string name)
    {
        var companies = await _companyService.SearchByNameAsync(name);
        return Ok(companies);
    }
}
