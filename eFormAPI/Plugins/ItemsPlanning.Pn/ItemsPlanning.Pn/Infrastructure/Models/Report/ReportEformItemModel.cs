// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace ItemsPlanning.Pn.Infrastructure.Models.Report
{
    using System;
    using System.Collections.Generic;

    public class ReportEformItemModel
    {
        public int Id { get; set; }
        public DateTime? MicrotingSdkCaseDoneAt { get; set; }
        public int MicrotingSdkCaseId { get; set; }
        public int eFormId { get; set; }
        public string ItemName { get; set; }
        public string ItemDescription { get; set; }
        public string DoneBy { get; set; } // worker name
        public int PostsCount { get; set; } // worker name
        public int ImagesCount { get; set; } // worker name

        public List<KeyValuePair<string, string>> CaseFields { get; set; }
            = new List<KeyValuePair<string, string>>();
    }
}