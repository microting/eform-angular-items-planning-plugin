// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models.Planning
{
    public class PlanningFieldsModel
    {
        public bool DeployedAtEnabled { get; set; }

        public bool DoneAtEnabled { get; set; }

        public bool DoneByUserNameEnabled { get; set; }

        public bool UploadedDataEnabled { get; set; }

        public bool LabelEnabled { get; set; }

        public bool DescriptionEnabled { get; set; }

        public bool PlanningNumberEnabled { get; set; }

        public bool LocationCodeEnabled { get; set; }

        public bool BuildYearEnabled { get; set; }

        public bool TypeEnabled { get; set; }

        public bool NumberOfImagesEnabled { get; set; }
        }
}