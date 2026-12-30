// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.eFormApi.BasePn.Infrastructure.Models.Common;

namespace ItemsPlanning.Pn.Infrastructure.Models.Planning
{
    public class PlanningTagModel : CommonDictionaryModel
    {
        public bool IsLocked { get; set; }
    }
}