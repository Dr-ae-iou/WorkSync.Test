using System;
using System.Collections.Generic;
using System.Text;

namespace WorkSync.Test.Utils
{
    public static class TestConfig
    {
        public const string BaseUrl = "https://localhost:7110";
        public const string LoginPath = "/Account/Login";
        public const string LeaveRequestPath = "/Employee/ApplyLeave";
        public const string OvertimePath = "/Employee/ApplyOvertime";
        public const string UndertimePath = "/Employee/ApplyUndertime";
        public const string MyRequestsPath = "/Employee/MyRequests";

        public const string EmployeeEmail = "ichi@example.com";
        public const string EmployeePassword = "Ichi123!";
    }
}
