using System;
using System.Data;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EduTSAdmin.Models;
using EduTSAdmin.Services;

namespace EduTSAdmin.ViewModels;

/// <summary>
/// ViewModel for the "SQL Query" page.
///
/// Allows the administrator to execute arbitrary SQL against the connected
/// database and view the results in a DataGrid (for SELECT) or as a
/// text message (for DML / DDL / errors).
/// </summary>
public sealed partial class SqlQueryViewModel : ViewModelBase
{
    private readonly IDatabaseService _db;

    // ─── Navigation metadata ──────────────────────────────────────────────────
    public override string TitleKey => "Nav_SqlQuery";

    // ─── Observable state ─────────────────────────────────────────────────────

    [ObservableProperty] private string _queryText = String.Empty;// "SELECT [CountryID], [Country] FROM [dbo].[tblCountries];";
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _resultMessage = string.Empty;
    [ObservableProperty] private bool _hasError;
    [ObservableProperty] private bool _hasTableResult;
    [ObservableProperty] private string _elapsedInfo = string.Empty;

    /// <summary>
    /// DataView bound to the result DataGrid.
    /// Set to non-null when the executed query returns a tabular result set.
    /// </summary>
    private DataView? _resultView;
    public DataView? ResultView
    {
        get => _resultView;
        private set => SetProperty(ref _resultView, value);
    }

    // ─── Constructor ──────────────────────────────────────────────────────────

    public SqlQueryViewModel(IDatabaseService db) => _db = db;

    // ─── Commands ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Executes the SQL in <see cref="QueryText"/>.
    /// Automatically chooses between SELECT (returns DataGrid) and
    /// non-query commands (returns affected-rows message).
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExecute))]
    private async Task ExecuteQueryAsync()
    {
        IsBusy = true;
        HasError = false;
        HasTableResult = false;
        ResultView = null;
        ResultMessage = string.Empty;

        try
        {
            var trimmedSql = QueryText.Trim();

            // Heuristic: if the query starts with SELECT/WITH/EXEC sp_help etc.,
            // treat it as a data-returning query; otherwise as a non-query command.
            var isSelect = trimmedSql.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase)
                        || trimmedSql.StartsWith("WITH", StringComparison.OrdinalIgnoreCase)
                        || trimmedSql.StartsWith("EXEC sp_", StringComparison.OrdinalIgnoreCase);

            QueryResult result;
            //if (isSelect)
            //    result = await _db.ExecuteQueryAsync(trimmedSql).ConfigureAwait(false);
            //else
            //    result = await _db.ExecuteNonQueryAsync(trimmedSql).ConfigureAwait(false);

            if (isSelect)
                result = await _db.ExecuteQueryAsync(trimmedSql);
            else
                result = await _db.ExecuteNonQueryAsync(trimmedSql);


            ElapsedInfo = $"Execution time: {result.Duration.TotalMilliseconds:F0} ms";

            if (result.IsSuccess)
            {
                if (result.Table is not null && result.Table.Rows.Count > 0)
                {
                    ResultView = result.Table.DefaultView;
                    HasTableResult = true;
                    ResultMessage = $"{result.Table.Rows.Count} row(s) returned.";
                }
                else
                {
                    ResultMessage = $"Command completed. Rows affected: {result.AffectedRows ?? 0}.";
                }
            }
            else
            {
                HasError = true;
                ResultMessage = result.ErrorMessage ?? "Unknown error.";
            }
        }
        catch (Exception ex)
        {
            HasError = true;
            ResultMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Clears the query text and result area.</summary>
    [RelayCommand]
    private void ClearQuery()
    {
        QueryText = string.Empty;
        ResultMessage = string.Empty;
        ResultView = null;
        HasTableResult = false;
        HasError = false;
        ElapsedInfo = string.Empty;
    }

    private bool CanExecute() => !string.IsNullOrWhiteSpace(QueryText) && !IsBusy;

    partial void OnIsBusyChanged(bool value) => ExecuteQueryCommand.NotifyCanExecuteChanged();
    partial void OnQueryTextChanged(string value) => ExecuteQueryCommand.NotifyCanExecuteChanged();
}
