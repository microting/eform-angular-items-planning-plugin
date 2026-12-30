// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsPlanning.Pn.Helpers;

using System;
using System.Globalization;

/// <summary>
/// The one order for planning tag names (#2126). Always Danish (a…z, æ, ø, å),
/// case-insensitive, regardless of the user's UI language, so every tag picker
/// shows the same order. The database collation (utf8mb4_general_ci) folds Å to A,
/// so tags are sorted in memory with this comparer instead of in SQL.
/// Needs ICU at runtime (InvariantGlobalization must stay off in the host).
/// </summary>
public static class TagNameComparer
{
    public static readonly StringComparer Danish =
        StringComparer.Create(CultureInfo.GetCultureInfo("da-DK"), ignoreCase: true);
}
