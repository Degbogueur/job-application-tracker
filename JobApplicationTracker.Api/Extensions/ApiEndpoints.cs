namespace JobApplicationTracker.Api.Extensions;

public static class ApiEndpoints
{
    private const string ApiBase = "api";

    public static class Companies
    {
        private const string Base = $"{ApiBase}/companies";

        public const string GetAll = Base;
        public const string GetById = $"{Base}/{{id:int}}";
        public const string GetByName = $"{Base}/by-name";
        public const string Create = Base;
        public const string Update = $"{Base}/{{id:int}}";
        public const string Delete = $"{Base}/{{id:int}}";
        public const string Search = $"{Base}/search";
    }

    public static class JobOffers
    {
        private const string Base = $"{ApiBase}/job-offers";

        public const string GetAll = Base;
        public const string GetById = $"{Base}/{{id:int}}";
        public const string Create = Base;
        public const string Update = $"{Base}/{{id:int}}";
        public const string Delete = $"{Base}/{{id:int}}";
        public const string FindExisting = $"{Base}/find-existing";
    }

    public static class JobApplications
    {
        private const string Base = $"{ApiBase}/job-applications";

        public const string GetAll = Base;
        public const string GetById = $"{Base}/{{id:int}}";
        public const string Create = Base;
        public const string Update = $"{Base}/{{id:int}}";
        public const string Delete = $"{Base}/{{id:int}}";
        public const string GetByUserId = $"{Base}/user/applications";
        public const string SubmitWorkflow = $"{Base}/workflow";
        public const string UpdateStatus = $"{Base}/{{id:int}}/status";
    }
}
