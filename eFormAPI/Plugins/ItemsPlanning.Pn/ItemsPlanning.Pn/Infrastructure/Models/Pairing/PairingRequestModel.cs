// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace ItemsPlanning.Pn.Infrastructure.Models.Pairing
{
    public class PairingRequestModel
    {
        public List<int> TagIds { get; set; }
          = new List<int>();

        public List<int> SiteIds { get; set; }
            = new List<int>();
    }
}
