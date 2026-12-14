using Microsoft.Playwright;
using WorkSync.Test.Utils;
using static Microsoft.Playwright.Assertions;
using static System.Net.Mime.MediaTypeNames;

namespace WorkSync.Test.Pages
{
    public class UndertimePage
    {
        private readonly IPage _page;

        public UndertimePage(IPage page)
        {
            _page = page;
        }

        public ILocator Form => _page.Locator("#undertimeForm");
        public ILocator UndertimeTypeSelect => _page.Locator("#undertimeType");
        public ILocator UndertimeDateInput => _page.Locator("#undertimeDate");
        public ILocator StartTimeInput => _page.Locator("#startTime");
        public ILocator EndTimeInput => _page.Locator("#endTime");
        public ILocator UndertimeDuration => _page.Locator("#undertimeDuration");
        public ILocator ReasonTextarea => _page.Locator("#reason");
        public ILocator CharacterCount => _page.Locator("#undertimeCharacterCount");
        private ILocator SubmitButton => _page.Locator("#undertimeForm button[type='submit']");
        private ILocator ResetButton => _page.Locator("#undertimeForm button[type='reset']");
        public ILocator SubmitModal => _page.Locator("#undertimeSubmitModal");
        private ILocator ConfirmSubmitButton => _page.Locator("#confirmUndertimeSubmit");

        public async Task NavigateAsync()
        {
            await _page.GotoAsync($"{TestConfig.BaseUrl}{TestConfig.UndertimePath}");
            await Expect(Form).ToBeVisibleAsync();
        }

        public async Task FillUndertimeFormAsync(
            string undertimeType,
            string undertimeDate,
            string startTime,
            string endTime,
            string reason)
        {
            if (!string.IsNullOrEmpty(undertimeType))
                await UndertimeTypeSelect.SelectOptionAsync(undertimeType);

            if (!string.IsNullOrEmpty(undertimeDate))
                await UndertimeDateInput.FillAsync(undertimeDate);

            if (!string.IsNullOrEmpty(startTime))
                await StartTimeInput.FillAsync(startTime);

            if (!string.IsNullOrEmpty(endTime))
                await EndTimeInput.FillAsync(endTime);

            if (!string.IsNullOrEmpty(reason))
                await ReasonTextarea.FillAsync(reason);
        }

        public async Task SubmitFormAsync()
        {
            await SubmitButton.ClickAsync();
        }

        public async Task ConfirmSubmitAsync()
        {
            await Expect(SubmitModal).ToBeVisibleAsync();
            await ConfirmSubmitButton.ClickAsync();
        }

        public async Task ClearFormAsync()
        {
            await ResetButton.ClickAsync();
        }
    }
}