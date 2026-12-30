// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models.Import
{
    using System;
    using System.Collections.Generic;
    using Microting.ItemsPlanningBase.Infrastructure.Enums;

    public class PlanningImportExcelModel
    {
        public int ExcelRow { get; set; }

        public string PlanningName { get; set; }

        public int? RepeatEvery { get; set; }

        public RepeatType? RepeatType { get; set; }

        public DateTime? RepeatUntil { get; set; }

        public DayOfWeek? DayOfWeek { get; set; }

        public int? DayOfMonth { get; set; }

        public string EFormName { get; set; }

        public int? EFormId { get; set; }

        public List<string> Tags { get; set; }
            = new List<string>();

        public List<PlanningImportFolderModel> Folders { get; set; }
            = new List<PlanningImportFolderModel>();
    }
}