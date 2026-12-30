// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models.Report
{
    using System.Collections.Generic;

    public class ReportEformModel
    {
        public string TemplateName { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public string TableName { get; set; }

        public List<string> DescriptionBlocks { get; set; }
            = new List<string>();

        public List<KeyValuePair<List<string>, List<string>>> ImageNames { get; set; }
            = new List<KeyValuePair<List<string>, List<string>>>();

        public List<KeyValuePair<int, string>> ItemHeaders { get; set; }
            = new List<KeyValuePair<int, string>>();

        public List<ReportEformItemModel> Items { get; set; }
            = new List<ReportEformItemModel>();

        public List<ReportEformPostModel> Posts { get; set; }
            = new List<ReportEformPostModel>();
        
        public ReportEformTextHeaderModel TextHeaders { get; set; }

        public List<string> NameTagsInEndPage { get; set; }
            = new List<string>();
    }
}
