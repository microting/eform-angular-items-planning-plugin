// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using Microting.eForm.Infrastructure.Models;

namespace ItemsPlanning.Pn.Infrastructure.Models.Planning
{
    using System.Collections.Generic;
    using Microting.eFormApi.BasePn.Infrastructure.Models.Common;

    public class PlanningPnModel
    {
        public int Id { get; set; }

        public string TranslatedName { get; set; }

        public List<PlanningNameTranslations> TranslationsName { get; set; }
            = new List<PlanningNameTranslations>();

        public string Description { get; set; }

        public string PlanningNumber { get; set; }

        public string LocationCode { get; set; }

        public string BuildYear { get; set; }

        public string Type { get; set; }

        public DateTime? LastExecutedTime { get; set; }

        public DateTime? NextExecutionTime { get; set; }

        public bool PushMessageSent { get; set; }

        public PlanningFolderModel Folder { get; set; }

        public PlanningReiterationModel Reiteration { get; set; }

        public PlanningEformModel BoundEform { get; set; }

        public PlanningFieldsModel EnabledFields { get; set; }

        public List<PlanningAssignedSitesModel> AssignedSites { get; set; }
            = new List<PlanningAssignedSitesModel>();

        public List<CommonDictionaryModel> Tags { get; set; }
            = new List<CommonDictionaryModel>();

        public List<int> TagsIds { get; set; }
            = new List<int>();

        public bool IsLocked { get; set; }

        public bool IsEditable { get; set; }

        public bool IsHidden { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}