// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models.Settings
{
    public class ItemsPlanningBaseSettings
    {
        public int  StartTime { get; set; }

        public int EndTime { get; set; }

        public string ReportHeaderName { get; set; }

        public string ReportSubHeaderName { get; set; }

        public string ReportImageName { get; set; }

    }
}