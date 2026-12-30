// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Controllers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using DocumentFormat.OpenXml.Spreadsheet;
    using Infrastructure.Models.Import;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microting.eFormApi.BasePn.Infrastructure.Models.API;
    using Microting.ItemsPlanningBase.Infrastructure.Const;
    using Infrastructure.Models.Planning;
    using Microting.eFormApi.BasePn.Infrastructure.Models.Common;
    using Services.PlanningImportService;
    using Services.PlanningService;

    [Authorize]
    public class PlanningController : Controller
    {
        private readonly IPlanningService _planningService;
        private readonly IPlanningImportService _planningImportService;

        public PlanningController(
            IPlanningService planningService,
            IPlanningImportService planningImportService)
        {
            _planningService = planningService;
            _planningImportService = planningImportService;
        }

        [HttpPost]
        [Route("api/items-planning-pn/plannings/index")]
        public async Task<OperationDataResult<Paged<PlanningPnModel>>> Index([FromBody] PlanningsRequestModel requestModel)
        {
            return await _planningService.Index(requestModel);
        }

        [HttpPost]
        [Route("api/items-planning-pn/plannings")]
        [Authorize(Policy = ItemsPlanningClaims.CreatePlannings)]
        public async Task<OperationResult> Create([FromBody] PlanningCreateModel createModel)
        {
            return await _planningService.Create(createModel);
        }

        [HttpGet]
        [Route("api/items-planning-pn/plannings")]
        public async Task<OperationDataResult<PlanningPnModel>> Read(int id)
        {
            return await _planningService.Read(id);
        }

        [HttpPut]
        [Route("api/items-planning-pn/plannings")]
        public async Task<OperationResult> Update([FromBody] PlanningUpdateModel updateModel)
        {
            return await _planningService.Update(updateModel);
        }

        [HttpDelete]
        [Route("api/items-planning-pn/plannings")]
        public async Task<OperationResult> Delete(int id)
        {
            return await _planningService.Delete(id);
        }

        /// <summary>
        /// import plannings from xlsx file (excel)
        /// </summary>
        /// <param name="uploadModel">excel file</param>
        /// <returns>operation result, true or false</returns>
        [HttpPost]
        [Route("api/items-planning-pn/plannings/import")]
        public async Task<OperationResult> Import(PlanningExcelUploadModel uploadModel)
        {
            return await _planningImportService.ImportPlannings(uploadModel.File.OpenReadStream());
        }

        /// <summary>
        /// multiple delete plannings
        /// </summary>
        /// <param name="planningIds">array witch planning ids</param>
        /// <returns>operation result, true or false</returns>
        [HttpPost]
        [Route("api/items-planning-pn/plannings/delete-multiple")]
        public async Task<OperationResult> MultipleDelete([FromBody] List<int> planningIds)
        {
            return await _planningService.MultipleDeletePlannings(planningIds);
        }

        [HttpDelete]
        [Route("api/items-planning-pn/plannings-case/delete")]
        public async Task<OperationResult> DeletePlanningCase(int planningCaseId)
        {
            return await _planningService.DeletePlanningCase(planningCaseId);
        }
    }
}