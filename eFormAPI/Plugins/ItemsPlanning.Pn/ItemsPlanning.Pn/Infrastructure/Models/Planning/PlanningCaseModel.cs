// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models.Planning
{
    using System;

    public class PlanningCaseModel
    {
        public int Id { get; set; }

        public DateTime Date { get; set; }

        public DateTime CreatedAt { get; set; }

        public string PlanningNumber { get; set; }

        public string LocationCode { get; set; }

        public string BuildYear { get; set; }

        public string Type { get; set; }

        public string Location { get; set; }

        public int Status { get; set; }

        public string FieldStatus { get; set; }

        public string Comment { get; set; }

        public int NumberOfImages { get; set; }

        public int SdkCaseId { get; set; }

        public int SdkeFormId { get; set; }
    }
}