// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Data.Seed.Data
{
    using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;
    using Microting.ItemsPlanningBase.Infrastructure.Const;

    public static class ItemsPlanningPermissionsSeedData
    {
        public static PluginPermission[] Data => new[]
        {
            new PluginPermission()
            {
                PermissionName = "Access ItemsPlanning Plugin",
                ClaimName = ItemsPlanningClaims.AccessItemsPlanningPlugin
            },
            new PluginPermission()
            {
                PermissionName = "Create Notification Rules",
                ClaimName = ItemsPlanningClaims.CreatePlannings
            },
            new PluginPermission()
            {
                PermissionName = "Edit Planning",
                ClaimName = ItemsPlanningClaims.EditPlanning
            },
            new PluginPermission()
            {
                PermissionName = "Obtain plannings",
                ClaimName = ItemsPlanningClaims.GetPlannings
            }
        };
    }
}