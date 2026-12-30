// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using ItemsPlanning.Pn.Infrastructure.Models.Planning;

namespace ItemsPlanning.Pn.Controllers
{
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
    using Infrastructure.Models.Report;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microting.eFormApi.BasePn.Infrastructure.Models.API;
    using Services.ItemsPlanningReportService;

    [Authorize]
    public class ItemsPlanningReportsController : Controller
    {
        private readonly IItemsPlanningReportService _reportService;

        public ItemsPlanningReportsController(IItemsPlanningReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpPost]
        [Route("api/items-planning-pn/reports")]
        public async Task<OperationDataResult<List<ReportEformModel>>> GenerateReport([FromBody]GenerateReportModel requestModel)
        {
            return await _reportService.GenerateReport(requestModel, false);
        }

        /// <summary>
        /// Download records export word
        /// </summary>
        /// <param name="requestModel">The request model.</param>
        /// <param name="type">docx or xlsx</param>
        [HttpGet]
        [Route("api/items-planning-pn/reports/file")]

        [ProducesResponseType(typeof(string), 400)]
        public async Task GenerateReportFile([FromQuery]DateTime dateFrom, [FromQuery]DateTime dateTo, [FromQuery]string tagIds, [FromQuery]string type)
        {
            var requestModel = new GenerateReportModel();
            var tags = tagIds?.Split(",").ToList();
            if (tags != null)
            {
                foreach (string tag in tags)
                {
                    requestModel.TagIds.Add(int.Parse(tag));
                }
            }
            requestModel.DateFrom = dateFrom;
            requestModel.DateTo = dateTo;
            requestModel.Type = type;
            var result = await _reportService.GenerateReportFile(requestModel);
            const int bufferSize = 4086;
            byte[] buffer = new byte[bufferSize];
            Response.OnStarting(async () =>
            {
                if (!result.Success)
                {
                    Response.ContentLength = result.Message.Length;
                    Response.ContentType = "text/plain";
                    Response.StatusCode = 400;
                    byte[] bytes = Encoding.UTF8.GetBytes(result.Message);
                    await Response.Body.WriteAsync(bytes, 0, result.Message.Length);
                    await Response.Body.FlushAsync();
                }
                else
                {
                    await using var wordStream = result.Model;
                    int bytesRead;
                    Response.ContentLength = wordStream.Length;
                    Response.ContentType = requestModel.Type == "docx"
                        ? "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
                        : "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                    while ((bytesRead = wordStream.Read(buffer, 0, buffer.Length)) > 0 &&
                           !HttpContext.RequestAborted.IsCancellationRequested)
                    {
                        await Response.Body.WriteAsync(buffer, 0, bytesRead);
                        await Response.Body.FlushAsync();
                    }
                }
            });
        }
    }
}