using Bogus;
using JobApplicationTracker.Api.Extensions;
using JobApplicationTracker.Api.Models.DTOs.Company;
using JobApplicationTracker.Api.Models.DTOs.JobApplication;
using JobApplicationTracker.Api.Models.DTOs.JobOffer;
using JobApplicationTracker.Api.Models.Entities;
using JobApplicationTracker.Api.Models.Enums;
using Microsoft.AspNetCore.Http;
using Org.BouncyCastle.Utilities;
using System.Text;
using static JobApplicationTracker.Api.Extensions.ApiEndpoints;

namespace JobApplicationTracker.Tests.UnitTests.Fixtures;

public static class TestDataBuilders
{
    public static class CompanyFakers
    {
        public static Faker<Company> GetCompanyFaker()
        {
            return new Faker<Company>()
                .RuleFor(c => c.Name, f => f.Company.CompanyName())
                .RuleFor(c => c.WebSite, f => f.Internet.Url())
                .RuleFor(c => c.Industry, f => f.Commerce.Department())
                .RuleFor(c => c.Location, f => f.Address.FullAddress());
        }

        public static CreateCompanyDto GenerateCreateCompanyDto()
        {
            var faker = new Faker();
            return new CreateCompanyDto(
                Name: faker.Company.CompanyName(),
                WebSite: faker.Internet.Url(),
                Industry: faker.Commerce.Department(),
                Location: faker.Address.City()
            );
        }
    }

    public static class JobOfferFakers
    {
        public static Faker<JobOffer> GetJobOfferFaker(int companyId)
        {
            string url = new Faker().Internet.Url();
            return new Faker<JobOffer>()
                .RuleFor(o => o.ReqId, f => f.Random.Replace("REQ#####"))
                .RuleFor(o => o.Title, f => f.Name.JobTitle())
                .RuleFor(o => o.Url, f => url)
                .RuleFor(o => o.NormalizedUrl, f => url.NormalizeUrl())
                .RuleFor(o => o.Source, f => f.PickRandom<JobSource>())
                .RuleFor(o => o.CompanyId, companyId);
        }

        public static CreateJobOfferDto GenerateCreateJobOfferDto(int companyId)
        {
            var faker = new Faker();
            return new CreateJobOfferDto(
                ReqId: faker.Random.Replace("REQ#####"),
                Title: faker.Name.JobTitle(),
                Description: faker.Lorem.Paragraph(),
                Url: faker.Internet.Url(),
                Source: faker.PickRandom<JobSource>(),
                DatePosted: faker.Date.Past(),
                ApplicationDeadline: null,
                Location: faker.Address.City(),
                SalaryMin: null,
                SalaryMax: null,
                CompanyId: companyId);
        }

        public static UpdateJobOfferDto GenerateUpdateJobOfferDto(int companyId = 1)
        {
            var faker = new Faker();
            return new UpdateJobOfferDto(
                ReqId: faker.Random.Replace("REQ#####"),
                Title: faker.Name.JobTitle(),
                Description: faker.Lorem.Paragraph(),
                Url: faker.Internet.Url(),
                Source: faker.PickRandom<JobSource>(),
                DatePosted: faker.Date.Past(),
                ApplicationDeadline: null,
                Location: faker.Address.City(),
                SalaryMin: null,
                SalaryMax: null,
                CompanyId: companyId);
        }
    }

    public static class JobApplicationFakers
    {
        public static Faker<JobApplication> GetJobApplicationFaker(
            int jobOfferId, string? userId = null)
        {
            return new Faker<JobApplication>()
                .RuleFor(a => a.ApplicationDate, DateTime.Now)
                .RuleFor(a => a.CurrentStatus, f => f.PickRandom<ApplicationStatus>())
                .RuleFor(a => a.InterestRate, f => f.Random.Int(1, 5))
                .RuleFor(a => a.JobOfferId, jobOfferId)
                .RuleFor(a => a.ResumeFilePath, f => f.System.FilePath())
                .RuleFor(a => a.CoverLetterFilePath, f => f.System.FilePath())
                .RuleFor(a => a.UserId, userId);
        }

        public static CreateJobApplicationDto GenerateCreateJobApplicationDto(int jobOfferId)
        {
            var faker = new Faker();
            return new CreateJobApplicationDto(
                ApplicationDate: DateTime.Now,
                CurrentStatus: faker.PickRandom<ApplicationStatus>(),
                ExpectedSalaryMin: faker.Finance.Amount(50_000, 100_000),
                ExpectedSalaryMax: faker.Finance.Amount(50_000, 100_000),
                InterestRate: faker.Random.Int(1, 5),
                Resume: GenerateFakeFormFile("resume.pdf", "application/pdf"),
                CoverLetter: GenerateFakeFormFile("cover_letter.pdf", "application/pdf"),
                Notes: faker.Random.Bool() ? faker.Lorem.Sentence() : null,
                JobOfferId: jobOfferId
            );
        }

        public static UpdateJobApplicationDto GenerateUpdateJobApplicationDto(int jobOfferId = 1)
        {
            var faker = new Faker();
            return new UpdateJobApplicationDto(
                ApplicationDate: DateTime.Now,
                CurrentStatus: faker.PickRandom<ApplicationStatus>(),
                ExpectedSalaryMin: faker.Finance.Amount(50_000, 100_000),
                ExpectedSalaryMax: faker.Finance.Amount(50_000, 100_000),
                InterestRate: faker.Random.Int(1, 5),
                Notes: faker.Random.Bool() ? faker.Lorem.Sentence() : null,
                JobOfferId: jobOfferId
            );
        }

        public static UpdateApplicationStatusDto GenerateUpdateApplicationStatusDto()
        {
            var faker = new Faker();
            return new UpdateApplicationStatusDto(
                Status: faker.PickRandom<ApplicationStatus>(),
                Date: faker.Date.Recent(),
                Notes: faker.Lorem.Sentence(),
                RejectionReason: faker.PickRandom<RejectionReason>(),
                RejectionDetails: faker.Lorem.Sentence()
            );
        }

        private static IFormFile GenerateFakeFormFile(string fileName, string contentType)
        {
            var content = new Faker().Lorem.Paragraphs();
            var bytes = Encoding.UTF8.GetBytes(content);
            var stream = new MemoryStream(bytes);

            return new FormFile(stream, 0, bytes.Length, "file", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = contentType
            };
        }
    }
}
