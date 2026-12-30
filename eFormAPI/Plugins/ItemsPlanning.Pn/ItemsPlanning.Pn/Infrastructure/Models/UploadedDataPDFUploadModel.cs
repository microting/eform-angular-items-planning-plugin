// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models
{
    using Microsoft.AspNetCore.Http;

    public class UploadedDataPDFUploadModel
    {
        public IFormFile File { get; set; }
        public int ItemCaseId { get; set; }
    }
}