// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models.Planning
{
    using System;
    using Microting.ItemsPlanningBase.Infrastructure.Enums;
    public class PlanningReiterationModel
    {
        public int RepeatEvery { get; set; }

        public RepeatType RepeatType { get; set; }

        public DayOfWeek? DayOfWeek { get; set; }

        public int? DayOfMonth { get; set; }

        public DateTime? RepeatUntil { get; set; }

        public DateTime? StartDate { get; set; }

        public int DaysBeforeRedeploymentPushMessage { get; set; }

        public bool PushMessageEnabled { get; set; }

        public bool PushMessageOnDeployment { get; set; }

        //public string InternalRepeatUntil { get; set; }
    }
}