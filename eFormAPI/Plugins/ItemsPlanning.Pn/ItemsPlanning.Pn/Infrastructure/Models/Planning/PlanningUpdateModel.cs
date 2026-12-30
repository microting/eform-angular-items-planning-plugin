// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace ItemsPlanning.Pn.Infrastructure.Models.Planning
{
    public class PlanningUpdateModel
    {
        public int Id { get; set; }

        public string Description { get; set; }

        public string PlanningNumber { get; set; }

        public string LocationCode { get; set; }

        public string BuildYear { get; set; }

        public string Type { get; set; }

        public PlanningFolderModel Folder { get; set; }

        public PlanningReiterationModel Reiteration { get; set; }

        public PlanningEformModel BoundEform { get; set; }

        public PlanningFieldsModel EnabledFields { get; set; }

        public List<PlanningNameTranslations> TranslationsName { get; set; }
            = new List<PlanningNameTranslations>();

        public List<int> TagsIds { get; set; }
            = new List<int>();
    }
}