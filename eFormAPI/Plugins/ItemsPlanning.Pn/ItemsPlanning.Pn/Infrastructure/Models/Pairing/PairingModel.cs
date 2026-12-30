// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models.Pairing
{
    using System.Collections.Generic;

    public class PairingModel
    {
        public int PlanningId { get; set; }
        public string PlanningName { get; set; }

        public List<PairingValueModel> PairingValues { get; set; }
            = new List<PairingValueModel>();
    }
}