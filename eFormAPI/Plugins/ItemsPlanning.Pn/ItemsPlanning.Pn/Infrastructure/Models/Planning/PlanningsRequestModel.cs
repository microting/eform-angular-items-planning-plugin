// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models.Planning
{
    using System.Collections.Generic;
    public class PlanningsRequestModel
    {
        public string NameFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public string Sort { get; set; }

        public int PageIndex { get; set; }

        public int Offset { get; set; }

        public bool IsSortDsc { get; set; }

        public int PageSize { get; set; }

        public List<int> TagIds { get; set; }
            = new List<int>();

        public List<int> DeviceUserIds { get; set; }
            = new List<int>();
    }
}