using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using WorkSync.Test.Pages;
using WorkSync.Test.Utils;

namespace WorkSync.Test.Tests
{
    [TestFixture]
    public class OvertimeTests : PageTest
    {
        public override BrowserNewContextOptions ContextOptions()
        {
            return new BrowserNewContextOptions
            {
                IgnoreHTTPSErrors = true
            };
        }

        [SetUp]
        public async Task SignInBeforeEachTest()
        {
            await Page.GotoAsync($"{TestConfig.BaseUrl}{TestConfig.LoginPath}");
            await Page.Locator("input[name='email']").FillAsync(TestConfig.EmployeeEmail);
            await Page.Locator("input[name='password']").FillAsync(TestConfig.EmployeePassword);
            await Page.Locator("button[type='submit']").ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        [Test, TestCaseSource(typeof(OvertimeTestData), nameof(OvertimeTestData.OvertimeCases))]
        public async Task VerifyOvertimeRequest(
            string caseName,
            string overtimeDate,
            string startTime,
            string endTime,
            string reason,
            bool isValidationExpected,
            string? invalidField,
            string? expectedSuccessMessage)
        {
            var overtimePage = new OvertimePage(Page);
            await overtimePage.NavigateAsync();
            await overtimePage.FillOvertimeFormAsync(overtimeDate, startTime, endTime, reason);
            await overtimePage.SubmitFormAsync();

            if (isValidationExpected)
            {
                await Expect(overtimePage.SubmitModal).ToBeHiddenAsync();
                await Expect(Page).ToHaveURLAsync(new Regex(TestConfig.OvertimePath, RegexOptions.IgnoreCase));

                if (invalidField == "overtimeReason" && !string.IsNullOrEmpty(reason))
                {
                    var actualReason = await overtimePage.ReasonTextarea.InputValueAsync();
                    Assert.That(actualReason.Length, Is.LessThan(10), $"[{caseName}] Expected reason to be under 10 characters.");
                }
                else if (caseName == "TC05_EndTimeBeforeOrEqualStartTime")
                {
                    var start = await overtimePage.StartTimeInput.InputValueAsync();
                    var end = await overtimePage.EndTimeInput.InputValueAsync();
                    Assert.That(TimeSpan.Parse(end), Is.LessThanOrEqualTo(TimeSpan.Parse(start)), $"[{caseName}] Expected end time to be before or equal to start time.");
                }
                else if (!string.IsNullOrEmpty(invalidField))
                {
                    var targetLocator = invalidField switch
                    {
                        "overtimeDate" => overtimePage.OvertimeDateInput,
                        "startTime" => overtimePage.StartTimeInput,
                        "endTime" => overtimePage.EndTimeInput,
                        _ => overtimePage.ReasonTextarea
                    };

                    var actualValue = await targetLocator.InputValueAsync();
                    Assert.That(string.IsNullOrWhiteSpace(actualValue), Is.True, $"[{caseName}] Expected {invalidField} to be empty.");
                }
            }
            else
            {
                await overtimePage.ConfirmSubmitAsync();
                await Expect(Page).ToHaveURLAsync(new Regex(TestConfig.MyRequestsPath, RegexOptions.IgnoreCase));
                await Expect(Page.Locator("body")).ToContainTextAsync(
                    "Overtime",
                    new LocatorAssertionsToContainTextOptions { IgnoreCase = true }
                );
            }
        }

        [Test]
        public async Task TC08_ClearOvertimeFormResetsFields()
        {
            var overtimePage = new OvertimePage(Page);
            await overtimePage.NavigateAsync();
            await overtimePage.FillOvertimeFormAsync(
                "2026-12-15",
                "18:00",
                "20:00",
                "Need extra time to finish sprint deliverables."
            );

            await overtimePage.ClearFormAsync();

            await Expect(overtimePage.OvertimeDateInput).ToHaveValueAsync("");
            await Expect(overtimePage.StartTimeInput).ToHaveValueAsync("");
            await Expect(overtimePage.EndTimeInput).ToHaveValueAsync("");
            await Expect(overtimePage.ReasonTextarea).ToHaveValueAsync("");
            await Expect(overtimePage.CharacterCount).ToHaveTextAsync("0");
        }
    }
}