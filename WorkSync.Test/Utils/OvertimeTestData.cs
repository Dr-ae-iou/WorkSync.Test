using NUnit.Framework;

namespace WorkSync.Test.Utils
{
    public static class OvertimeTestData
    {
        public static IEnumerable<TestCaseData> OvertimeCases()
        {
            yield return new TestCaseData(
                "TC01_ValidOvertimeRequest",
                "2026-12-15",
                "18:00",
                "20:00",
                "Need extra time to finish sprint deliverables.",
                false,
                null,
                "Your overtime request has been submitted successfully!"
            ).SetName("TC01_ValidOvertimeRequest");

            yield return new TestCaseData(
                "TC02_MissingOvertimeDate",
                "",
                "18:00",
                "20:00",
                "Need extra time to finish sprint deliverables.",
                true,
                "overtimeDate",
                null
            ).SetName("TC02_MissingOvertimeDate");

            yield return new TestCaseData(
                "TC03_MissingStartTime",
                "2026-12-15",
                "",
                "20:00",
                "Need extra time to finish sprint deliverables.",
                true,
                "startTime",
                null
            ).SetName("TC03_MissingStartTime");

            yield return new TestCaseData(
                "TC04_MissingEndTime",
                "2026-12-15",
                "18:00",
                "",
                "Need extra time to finish sprint deliverables.",
                true,
                "endTime",
                null
            ).SetName("TC04_MissingEndTime");

            yield return new TestCaseData(
                "TC05_EndTimeBeforeOrEqualStartTime",
                "2026-12-15",
                "20:00",
                "18:00",
                "Need extra time to finish sprint deliverables.",
                true,
                "endTime",
                null
            ).SetName("TC05_EndTimeBeforeOrEqualStartTime");

            yield return new TestCaseData(
                "TC06_EmptyOvertimeReason",
                "2026-12-15",
                "18:00",
                "20:00",
                "",
                true,
                "overtimeReason",
                null
            ).SetName("TC06_EmptyOvertimeReason");

            yield return new TestCaseData(
                "TC07_OvertimeReasonTooShort",
                "2026-12-15",
                "18:00",
                "20:00",
                "Short",
                true,
                "overtimeReason",
                null
            ).SetName("TC07_OvertimeReasonTooShort");
        }
    }
}