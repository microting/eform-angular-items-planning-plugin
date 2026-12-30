// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Services.PlanningImportService
{
    using System.IO;
    using System.Threading.Tasks;
    using Infrastructure.Models.Import;
    using Microting.eFormApi.BasePn.Infrastructure.Models.API;

    public interface IPlanningImportService
    {
        Task<OperationDataResult<ExcelParseResult>> ImportPlannings(Stream excelStream);
    }
}