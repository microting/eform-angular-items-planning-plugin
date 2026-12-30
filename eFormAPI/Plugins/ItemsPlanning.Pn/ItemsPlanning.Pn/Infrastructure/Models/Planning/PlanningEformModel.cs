// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models.Planning
{
    public class PlanningEformModel
    {
        public int RelatedEFormId { get; set; }

        public bool IsEformRemoved { get; set; }

        public string RelatedEFormName { get; set; }
    }
}