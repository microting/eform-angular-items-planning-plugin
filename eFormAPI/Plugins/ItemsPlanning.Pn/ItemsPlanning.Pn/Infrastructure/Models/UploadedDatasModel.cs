// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models
{
    using System.Collections.Generic;

    public class UploadedDatasModel
    {
        public int Total { get; set; }
        public List<UploadedDataModel> UploadedDatas { get; set; }
            = new List<UploadedDataModel>();
    }
}