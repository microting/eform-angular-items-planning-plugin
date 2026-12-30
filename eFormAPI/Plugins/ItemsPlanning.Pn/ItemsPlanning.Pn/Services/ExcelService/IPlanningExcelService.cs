// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Threading.Tasks;
using ItemsPlanning.Pn.Infrastructure.Models.Report;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;

namespace ItemsPlanning.Pn.Services.ExcelService
{
    using System.Collections.Generic;
    using System.IO;
    using Infrastructure.Models.Import;

    public interface IPlanningExcelService
    {
        List<PlanningImportExcelModel> ParsePlanningImportFile(Stream excelStream);

        Task<OperationDataResult<Stream>> GenerateExcelDashboard(List<ReportEformModel> reportModel);
    }
}