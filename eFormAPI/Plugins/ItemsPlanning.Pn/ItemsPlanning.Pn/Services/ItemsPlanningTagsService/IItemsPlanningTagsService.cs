// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Services.ItemsPlanningTagsService
{
    using Infrastructure.Models.Planning;
    using Microting.eFormApi.BasePn.Infrastructure.Models.API;
    using Microting.eFormApi.BasePn.Infrastructure.Models.Common;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IItemsPlanningTagsService
    {
        Task<OperationDataResult<List<PlanningTagModel>>> GetItemsPlanningTags();

        Task<OperationResult> UpdateItemsPlanningTag(PlanningTagModel requestModel);

        Task<OperationResult> DeleteItemsPlanningTag(int id);

        Task<OperationDataResult<PlanningTagModel>> CreateItemsPlanningTag(PlanningTagModel requestModel);

		Task<OperationResult> BulkPlanningTags(PlanningBulkTagModel requestModel);
	}
}