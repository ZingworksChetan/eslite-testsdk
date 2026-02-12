using ESLite_TestSDK.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ESLite_TestSDK.Extensions
{
    public class DailyInspLogsExt : ZWES2020_ZWESDailyInspectionLogEntry
    {
        public c_logs_form logsForm => Logs_form;

    }
}
