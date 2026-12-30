// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Controllers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Infrastructure.Models;
    using Infrastructure.Models.Pairing;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microting.eFormApi.BasePn.Infrastructure.Models.API;
    using ItemsPlanning.Pn.Infrastructure.Models.Planning;
    using Services.PairingService;

    [Authorize]
    public class PairingController : Controller
    {
        private readonly IPairingService _pairingService;

        public PairingController(IPairingService pairingService)
        {
            _pairingService = pairingService;
        }

        [HttpPost]
        [Route("api/items-planning-pn/pairings")]
        public async Task<OperationDataResult<PairingsModel>> GetAllPairings([FromBody] PairingRequestModel requestModel)
        {
            return await _pairingService.GetAllPairings(requestModel);
        }

        [HttpPut]
        [Route("api/items-planning-pn/pairings")]
        public async Task<OperationResult> UpdatePairings([FromBody] List<PairingUpdateModel> requestModel)
        {
            return await _pairingService.UpdatePairings(requestModel);
        }

        [HttpPost]
        [Route("api/items-planning-pn/pairings/single")]
        public async Task<OperationResult> AssignPlanning([FromBody] PlanningAssignSitesModel requestModel)
        {
            return await _pairingService.PairSingle(requestModel);
        }
    }
}