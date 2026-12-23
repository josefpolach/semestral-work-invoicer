using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Invoicing.App.Services;
using Invoicing.App.Texts;
using Invoicing.Core.Parties;
using Invoicing.Core.Repositories;
using Microsoft.Data.Sqlite;

namespace Invoicing.App.ViewModels;

/// <summary>Creates a customer while an invoice draft remains open.</summary>
public partial class NewCustomerViewModel : ObservableObject
{
    private readonly ICustomerRepository _customers;
    private readonly CompanyLookup _lookup;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string? _error;

    internal NewCustomerViewModel(ICustomerRepository customers, CompanyLookup lookup)
    {
        _customers = customers;
        _lookup = lookup;
        Editor.PropertyChanged += (_, _) => SaveCommand.NotifyCanExecuteChanged();
    }

    internal event Action? CloseRequested;
    internal Customer? CreatedCustomer { get; private set; }
    public CustomerEditViewModel Editor { get; } = new(new());

    partial void OnIsBusyChanged(bool value)
    {
        SaveCommand.NotifyCanExecuteChanged();
        LoadCompanyCommand.NotifyCanExecuteChanged();
        CancelCommand.NotifyCanExecuteChanged();
    }

    private bool CanAct() => !IsBusy;
    private bool CanSave() => CanAct() && Editor.IsValid;

    [RelayCommand(CanExecute = nameof(CanAct))]
    private Task LoadCompanyAsync() => RunBusyAsync(() => _lookup.ApplyAsync(Editor.Form));

    [RelayCommand(CanExecute = nameof(CanAct))]
    private void Cancel() => CloseRequested?.Invoke();

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        await RunBusyAsync(CreateAsync);
        if (CreatedCustomer is not null)
        {
            CloseRequested?.Invoke();
        }
    }

    private async Task CreateAsync()
    {
        var customer = Editor.ReadForm();
        try
        {
            await _customers.SaveAsync(customer);
            CreatedCustomer = customer;
        }
        catch (SqliteException)
        {
            Error = UiTexts.CustomerSaveFailed;
        }
    }

    private async Task RunBusyAsync(Func<Task> action)
    {
        IsBusy = true;
        Error = null;
        try
        {
            await action();
        }
        finally
        {
            IsBusy = false;
        }
    }
}
