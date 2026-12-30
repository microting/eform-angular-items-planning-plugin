// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Data.Seed.Data
{
    using Microting.eFormApi.BasePn.Abstractions;
    using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;

    public class ItemsPlanningConfigurationSeedData : IPluginConfigurationSeedData
    {
        private const string TagItemsPlanningBaseSettingsName = "ItemsPlanningBaseSettings";
        public PluginConfigurationValue[] Data => new[]
        {
            new PluginConfigurationValue()
            {
                Name = $"{TagItemsPlanningBaseSettingsName}:ReportSubHeaderName",
                Value = ""
            },
            new PluginConfigurationValue()
            {
                Name = $"{TagItemsPlanningBaseSettingsName}:ReportHeaderName",
                Value = ""
            },
            new PluginConfigurationValue()
            {
                Name = $"{TagItemsPlanningBaseSettingsName}:StartTime",
                Value = "5"
            },
            new PluginConfigurationValue()
            {
                Name = $"{TagItemsPlanningBaseSettingsName}:EndTime",
                Value = "7"
            },
            new PluginConfigurationValue()
            {
                Name = $"{TagItemsPlanningBaseSettingsName}:ReportImageName",
                Value = ""
            }
        };
    }
}