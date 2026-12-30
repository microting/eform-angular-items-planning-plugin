// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.


namespace ItemsPlanning.Pn.Controllers
{
    using Infrastructure.Models.Planning;
    using Services.ItemsPlanningTagsService;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microting.eFormApi.BasePn.Infrastructure.Models.API;
    using Microting.eFormApi.BasePn.Infrastructure.Models.Common;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    [Authorize]
    [Route("api/items-planning-pn/tags")]
    public class ItemsPlanningTagsController : Controller
    {
        private readonly IItemsPlanningTagsService _itemsPlanningTagsService;

        public ItemsPlanningTagsController(IItemsPlanningTagsService itemsPlanningTagsService)
        {
            _itemsPlanningTagsService = itemsPlanningTagsService;
        }

        [HttpGet]
        public async Task<OperationDataResult<List<PlanningTagModel>>> GetItemsPlanningTags()
        {
            return await _itemsPlanningTagsService.GetItemsPlanningTags();
        }

        [HttpPost]
        public async Task<OperationDataResult<PlanningTagModel>> CreateItemsPlanningTag([FromBody] PlanningTagModel requestModel)
        {
            return await _itemsPlanningTagsService.CreateItemsPlanningTag(requestModel);
        }

        [HttpPut]
        public async Task<OperationResult> UpdateItemsPlanningTag([FromBody] PlanningTagModel requestModel)
        {
            return await _itemsPlanningTagsService.UpdateItemsPlanningTag(requestModel);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<OperationResult> DeleteItemsPlanningTag(int id)
        {
            return await _itemsPlanningTagsService.DeleteItemsPlanningTag(id);
		}

        [HttpPost]
        [Route("bulk")]
        public async Task<OperationResult> BulkPlanningTags([FromBody] PlanningBulkTagModel requestModel)
        {
	        return await _itemsPlanningTagsService.BulkPlanningTags(requestModel);
        }
	}
}