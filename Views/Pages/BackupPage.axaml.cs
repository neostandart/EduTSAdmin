using Avalonia;
using Avalonia.Controls;
using EduTSAdmin.ViewModels;

namespace EduTSAdmin.Views.Pages;

public partial class BackupPage : UserControl
{
    public BackupPage() => InitializeComponent();


    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        // Forcibly updating the database backup list
        if (DataContext is BackupViewModel viewModel)
            viewModel.RefreshCommand?.Execute(this);
    }
}
