using System;
using System.Data;

namespace EduTSAdmin.Models;

/// <summary>
/// Encapsulates the result of an arbitrary SQL command execution.
/// Exactly one of <see cref="Table"/>, <see cref="AffectedRows"/>, or
/// <see cref="ErrorMessage"/> will be populated, depending on the command type.
/// </summary>
public sealed class QueryResult
{
    // ─── Success ─────────────────────────────────────────────────────────────

    /// <summary>Result set from a SELECT query. Null for non-query commands.</summary>
    public DataTable? Table { get; init; }

    /// <summary>Rows affected by DML (INSERT/UPDATE/DELETE). Null for SELECT.</summary>
    public int? AffectedRows { get; init; }

    // ─── Status ───────────────────────────────────────────────────────────────

    /// <summary>True if the command completed without exceptions.</summary>
    public bool IsSuccess { get; init; }

    /// <summary>Error description when <see cref="IsSuccess"/> is false.</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>Wall-clock time the command took to execute.</summary>
    public TimeSpan Duration { get; init; }

    // ─── Factory helpers ──────────────────────────────────────────────────────

    public static QueryResult Success(DataTable table, TimeSpan duration)
        => new() { IsSuccess = true, Table = table, Duration = duration };

    public static QueryResult Success(int affectedRows, TimeSpan duration)
        => new() { IsSuccess = true, AffectedRows = affectedRows, Duration = duration };

    public static QueryResult Failure(string error, TimeSpan duration)
        => new() { IsSuccess = false, ErrorMessage = error, Duration = duration };
}
