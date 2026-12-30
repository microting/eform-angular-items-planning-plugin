// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models.Pairing
{
    using System.Collections.Generic;
    using Microting.eFormApi.BasePn.Infrastructure.Models.Common;

    public class PairingsModel
    {
        public List<CommonDictionaryModel> DeviceUsers { get; set; }
            = new List<CommonDictionaryModel>();

        public List<PairingModel> Pairings { get; set; }
            = new List<PairingModel>();
    }
}