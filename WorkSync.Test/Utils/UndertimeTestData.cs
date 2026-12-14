using NUnit.Framework;

namespace WorkSync.Test.Utils
{
    public static class UndertimeTestData
    {
        public static IEnumerable<TestCaseData> UndertimeCases()
        {
            yield return new TestCaseData(
                "TC01_ValidLateArrivalRequest",
                "Late Arrival",
                "2026-12-15",
                "09:30",
                "08:00",
                "Morning medical appointment before work.",
                false,
                null,
                "Your undertime request has been submitted successfully!"
            ).SetName("TC01_ValidLateArrivalRequest");

            yield return new TestCaseData(
                "TC02_ValidEarlyDepartureRequest",
                "Early Departure",
                "2026-12-15",
                "15:00",
                "17:00",
                "Family matter that needs afternoon attention.",
                false,
                null,
                "Your undertime request has been submitted successfully!"
            ).SetName("TC02_ValidEarlyDepartureRequest");

            yield return new TestCaseData(
                "TC03_MissingUndertimeType",
                "",
                "2026-12-15",
                "09:30",
                "08:00",
                "Morning medical appointment before work.",
                true,
                "undertimeType",
                null
            ).SetName("TC03_MissingUndertimeType");

            yield return new TestCaseData(
                "TC04_MissingUndertimeDate",
                "Late Arrival",
                "",
                "09:30",
                "08:00",
                "Morning medical appointment before work.",
                true,
                "undertimeDate",
                null
            ).SetName("TC04_MissingUndertimeDate");

            yield return new TestCaseData(
                "TC05_MissingStartTime",
                "Late Arrival",
                "2026-12-15",
                "",
                "08:00",
                "Morning medical appointment before work.",
                true,
                "startTime",
                null
            ).SetName("TC05_MissingStartTime");

            yield return new TestCaseData(
                "TC06_MissingEndTime",
                "Late Arrival",
                "2026-12-15",
                "09:30",
                "",
                "Morning medical appointment before work.",
                true,
                "endTime",
                null
            ).SetName("TC06_MissingEndTime");

            yield return new TestCaseData(
                "TC07_InvalidLateArrivalTimeOrder",
                "Late Arrival",
                "2026-12-15",
                "07:30",
                "08:00",
                "Morning medical appointment before work.",
                true,
                "startTime",
                null
            ).SetName("TC07_InvalidLateArrivalTimeOrder");

            yield return new TestCaseData(
                "TC08_ReasonTooShort",
                "Early Departure",
                "2026-12-15",
                "15:00",
                "17:00",
                "Too short",
                true,
                "reason",
                null
            ).SetName("TC08_ReasonTooShort");
        }
    }
}