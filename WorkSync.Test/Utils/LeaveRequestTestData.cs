using NUnit.Framework;

namespace WorkSync.Test.Utils
{
    public static class LeaveRequestTestData
    {
        public static IEnumerable<TestCaseData> LeaveRequestCases()
        {
            yield return new TestCaseData(
                "TC01_ValidLeaveRequest",
                "Vacation Leave",
                "2027-01-15",
                "2027-01-16",
                "Family trip planned ahead of schedule.",
                false,
                null,
                "Vacation Leave"
            ).SetName("TC01_ValidLeaveRequest");

            yield return new TestCaseData(
                "TC02_MissingLeaveType",
                "",
                "2027-01-15",
                "2027-01-16",
                "Family trip planned ahead of schedule.",
                true,
                "leaveType",
                null
            ).SetName("TC02_MissingLeaveType");

            yield return new TestCaseData(
                "TC03_MissingStartDate",
                "Sick Leave",
                "",
                "2027-01-16",
                "Feeling unwell and need rest.",
                true,
                "startDate",
                null
            ).SetName("TC03_MissingStartDate");

            yield return new TestCaseData(
                "TC04_MissingEndDate",
                "Personal Leave",
                "2027-01-15",
                "",
                "Attending personal errands.",
                true,
                "endDate",
                null
            ).SetName("TC04_MissingEndDate");

            yield return new TestCaseData(
                "TC05_EmptyReason",
                "Emergency Leave",
                "2027-01-15",
                "2027-01-15",
                "",
                true,
                "reason",
                null
            ).SetName("TC05_EmptyReason");

            yield return new TestCaseData(
                "TC06_ReasonTooShort",
                "Vacation Leave",
                "2027-01-15",
                "2027-01-16",
                "Too short",
                true,
                "reason",
                null
            ).SetName("TC06_ReasonTooShort");
        }
    }
}