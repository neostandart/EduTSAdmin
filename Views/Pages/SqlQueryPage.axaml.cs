using System;
using Avalonia;
using Avalonia.Reactive;
using Avalonia.Controls;
using System.Data;

namespace EduTSAdmin.Views.Pages;

public partial class SqlQueryPage : UserControl
{
    private IDisposable? _subscription;

    public SqlQueryPage()
    {
        InitializeComponent();

    }

    void buildResultStructure()
    {
        ResultDG.Columns.Clear();

        if (ResultDG.ItemsSource is DataView dv && dv.Table is DataTable dt)
        {
            Console.WriteLine("buildResultStructure");
            foreach (DataColumn clm in dt.Columns)
            {
                if (clm.DataType == typeof(bool))
                {
                    ResultDG.Columns.Add(new DataGridCheckBoxColumn() { Header = clm.ColumnName, Binding = new Avalonia.Data.Binding($"Row.ItemArray[{clm.Ordinal}]") });
                }
                else
                {
                    ResultDG.Columns.Add(new DataGridTextColumn() { Header = clm.ColumnName, Binding = new Avalonia.Data.Binding($"Row.ItemArray[{clm.Ordinal}]") });
                }
            }

        }

    }


    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        _subscription = ResultDG.GetObservable(DataGrid.ItemsSourceProperty).Subscribe(
            new AnonymousObserver<System.Collections.IEnumerable?>(value => buildResultStructure())
            );
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);

        _subscription?.Dispose();
    }

}
