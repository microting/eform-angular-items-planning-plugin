// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Sentry;

namespace ItemsPlanning.Pn.Services.ItemsPlanningPnSettingsService;

using Infrastructure.Models.Settings;
using ItemsPlanningLocalizationService;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microting.eFormApi.BasePn.Infrastructure.Helpers.PluginDbOptions;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;
using Microting.ItemsPlanningBase.Infrastructure.Data;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

public class ItemsPlanningPnSettingsService(
    ILogger<ItemsPlanningPnSettingsService> logger,
    IItemsPlanningLocalizationService itemsPlanningLocalizationService,
    ItemsPlanningPnDbContext dbContext,
    IPluginDbOptions<ItemsPlanningBaseSettings> options,
    IHttpContextAccessor httpContextAccessor)
    : IItemsPlanningPnSettingsService
{
#pragma warning disable CS1998
    public async Task<OperationDataResult<ItemsPlanningBaseSettings>> GetSettings()
#pragma warning restore CS1998
    {
        try
        {
            var option = options.Value;

            return new OperationDataResult<ItemsPlanningBaseSettings>(true, option);
        }
        catch (Exception e)
        {
            SentrySdk.CaptureException(e);
            logger.LogError(e.Message);
            logger.LogTrace(e.StackTrace);
            return new OperationDataResult<ItemsPlanningBaseSettings>(false,
                itemsPlanningLocalizationService.GetString("ErrorWhileObtainingItemsPlanningSettings"));
        }
    }

    public async Task<OperationResult> UpdateSettings(ItemsPlanningBaseSettings itemsPlanningBaseSettings)
    {
        try
        {
            await options.UpdateDb(settings =>
            {
                settings.StartTime = itemsPlanningBaseSettings.StartTime;
                settings.EndTime = itemsPlanningBaseSettings.EndTime;
                settings.ReportHeaderName = itemsPlanningBaseSettings.ReportHeaderName;
                settings.ReportSubHeaderName = itemsPlanningBaseSettings.ReportSubHeaderName;
                settings.ReportImageName = itemsPlanningBaseSettings.ReportImageName;
            }, dbContext, UserId);

            return new OperationResult(true,
                itemsPlanningLocalizationService.GetString("SettingsHaveBeenUpdatedSuccessfully"));
        }
        catch (Exception e)
        {
            SentrySdk.CaptureException(e);
            logger.LogError(e.Message);
            logger.LogTrace(e.StackTrace);
            return new OperationResult(false,
                itemsPlanningLocalizationService.GetString("ErrorWhileUpdatingSettings"));
        }
    }

    public int UserId
    {
        get
        {
            var value = httpContextAccessor?.HttpContext.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return value == null ? 0 : int.Parse(value);
        }
    }
}