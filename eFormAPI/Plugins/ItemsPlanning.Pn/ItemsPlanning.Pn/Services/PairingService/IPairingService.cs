// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using ItemsPlanning.Pn.Infrastructure.Models.Planning;

namespace ItemsPlanning.Pn.Services.PairingService
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Infrastructure.Models;
    using Infrastructure.Models.Pairing;
    using Microting.eFormApi.BasePn.Infrastructure.Models.API;

    public interface IPairingService
    {
        Task<OperationDataResult<PairingsModel>> GetAllPairings(PairingRequestModel pairingRequestModel);
        Task<OperationResult> PairSingle(PlanningAssignSitesModel requestModel);
        Task<OperationResult> UpdatePairings(List<PairingUpdateModel> updateModels);
    }
}