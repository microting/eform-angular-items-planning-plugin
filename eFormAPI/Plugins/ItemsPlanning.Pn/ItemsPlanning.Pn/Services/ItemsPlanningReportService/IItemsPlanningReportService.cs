// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Services.ItemsPlanningReportService
{
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using Infrastructure.Models.Report;
    using Microting.eFormApi.BasePn.Infrastructure.Models.API;

    public interface IItemsPlanningReportService
    {
        Task<OperationDataResult<List<ReportEformModel>>> GenerateReport(GenerateReportModel model, bool isDocx);
        Task<OperationDataResult<Stream>> GenerateReportFile(GenerateReportModel model);
    }
}