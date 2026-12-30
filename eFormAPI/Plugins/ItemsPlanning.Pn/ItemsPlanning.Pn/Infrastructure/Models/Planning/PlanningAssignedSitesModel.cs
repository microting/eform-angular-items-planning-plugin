// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models.Planning
{
    public class PlanningAssignedSitesModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int SiteId { get; set; }

        public int Status { get; set; }
    }
}