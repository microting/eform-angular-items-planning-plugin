// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Services.PlanningService
{
    using System.Threading.Tasks;
    using Microting.eFormApi.BasePn.Infrastructure.Models.API;
    using Infrastructure.Models.Planning;
    using System.Collections.Generic;
    using Microting.eFormApi.BasePn.Infrastructure.Models.Common;

    public interface IPlanningService
    {
        Task<OperationDataResult<Paged<PlanningPnModel>>> Index(PlanningsRequestModel requestModel);

        Task<OperationResult> Create(PlanningCreateModel model);

        Task<OperationDataResult<PlanningPnModel>> Read(int planningId);

        Task<OperationResult> Update(PlanningUpdateModel updateModel);

        Task<OperationResult> Delete(int id);

        Task<OperationResult> MultipleDeletePlannings(List<int> planningIds);

        Task<OperationResult> DeletePlanningCase(int planningCaseId);
    }
}