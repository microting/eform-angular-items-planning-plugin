// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Infrastructure.Models.Planning;

public class PlanningNameTranslations
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string LocaleName { get; set; }
    public string Language { get; set; }

    public int LanguageId { get; set; }
}