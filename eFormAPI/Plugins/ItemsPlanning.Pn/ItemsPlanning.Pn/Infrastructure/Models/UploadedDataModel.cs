// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace ItemsPlanning.Pn.Infrastructure.Models
{
    public class UploadedDataModel
    {
        public int Id { get; set; }

        public int PlanningCaseId { get; set; }

        public string Checksum { get; set; }

        public string Extension { get; set; }

        public string CurrentFile { get; set; }

        public string UploaderType { get; set; }

        public string FileLocation { get; set; }

        public string FileName { get; set; }

    }
}