using Microsoft.Playwright;
using WorkSync.Test.Utils;
using static Microsoft.Playwright.Assertions;

namespace WorkSync.Test.Pages
{
    public class LeaveRequestPage
    {
        private readonly IPage _page;

        public LeaveRequestPage(IPage page)
        {
            _page = page;
        }

        public ILocator Form => _page.Locator("#leaveApplicationForm");
        public ILocator LeaveTypeSelect => _page.Locator("#leaveType");
        public ILocator StartDateInput => _page.Locator("#startDate");
        public ILocator EndDateInput => _page.Locator("#endDate");
        public ILocator ReasonTextarea => _page.Locator("#reason");
        public ILocator CharacterCount => _page.Locator("#characterCount");
        public ILocator SubmitConfirmModal => _page.Locator("#submitConfirmModal");
        private ILocator SubmitButton => _page.Locator("#leaveApplicationForm button[type='submit']");
        private ILocator ConfirmSubmitButton => _page.Locator("#confirmSubmitButton");
        private ILocator ResetButton => _page.Locator("#leaveApplicationForm button[type='reset']");

        public async Task NavigateAsync()
        {
            await _page.GotoAsync($"{TestConfig.BaseUrl}{TestConfig.LeaveRequestPath}");
            await Expect(Form).ToBeVisibleAsync();
        }

        public async Task FillLeaveRequestFormAsync(string leaveType, string startDate, string endDate, string reason)
        {
            if (!string.IsNullOrEmpty(leaveType))
                await LeaveTypeSelect.SelectOptionAsync(leaveType);

            if (!string.IsNullOrEmpty(startDate))
                await StartDateInput.FillAsync(startDate);

            if (!string.IsNullOrEmpty(endDate))
                await EndDateInput.FillAsync(endDate);

            if (!string.IsNullOrEmpty(reason))
                await ReasonTextarea.FillAsync(reason);
        }

        public async Task SubmitFormAsync()
        {
            await SubmitButton.ClickAsync();
        }

        public async Task ConfirmSubmitAsync()
        {
            await Expect(SubmitConfirmModal).ToBeVisibleAsync();
            await ConfirmSubmitButton.ClickAsync();
        }

        public async Task ClearFormAsync()
        {
            await ResetButton.ClickAsync();
        }
    }
}