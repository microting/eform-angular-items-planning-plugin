// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace ItemsPlanning.Pn.Messages
{
    // ReSharper disable once InconsistentNaming
    public class eFormCaseUpdated
    {
        public int caseId { get; protected set; }

        public eFormCaseUpdated(int caseId)
        {
            this.caseId = caseId;
        }
    }
}