// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Services.ItemsPlanningPnSettingsService
{
    using System.Threading.Tasks;
    using Infrastructure.Models.Settings;
    using Microting.eFormApi.BasePn.Infrastructure.Models.API;

    public interface IItemsPlanningPnSettingsService
    {
        Task<OperationDataResult<ItemsPlanningBaseSettings>> GetSettings();
        Task<OperationResult> UpdateSettings(ItemsPlanningBaseSettings itemsPlanningBaseSettings);

    }
}