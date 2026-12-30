// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace ItemsPlanning.Pn.Infrastructure.Models.Planning
{
    public class PlanningCasesModel
    {
        public int Total { get; set; }
        public List<PlanningCaseModel> Items { get; set; }
            = new List<PlanningCaseModel>();
    }
}