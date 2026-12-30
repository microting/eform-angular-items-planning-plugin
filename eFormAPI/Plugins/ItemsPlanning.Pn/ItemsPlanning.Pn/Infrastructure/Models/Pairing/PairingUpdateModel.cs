// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models.Pairing
{
    public class PairingUpdateModel
    {
        public int PlanningId { get; set; }

        public int DeviceUserId { get; set; }

        public bool Paired { get; set; }
    }
}