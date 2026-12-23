using Invoicing.App.ViewModels;
using Invoicing.Core.Parties;

namespace Invoicing.App.Services;

public interface IDialogService
{
    Task ShowMessageAsync(string message);
    Task<bool> ConfirmAsync(string message);
    Task<Stream?> PickPdfAsync(string filename);
    Task ShowDocumentAsync(DocumentDetailViewModel model);
    Task<Customer?> CreateCustomerAsync();
    Task<bool> ShowEmailAsync(SendEmailViewModel model);
}
