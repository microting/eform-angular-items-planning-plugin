// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models.Import
{
    public class PlanningImportFolderModel
    {
        public int? Id { get; set; }
        public string Label { get; set; }
        public string Description { get; set; }

        public int? ParentId { get; set; }

        public int Level { get; set; }
    }
}