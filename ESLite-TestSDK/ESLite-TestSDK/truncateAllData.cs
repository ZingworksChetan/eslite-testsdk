using ESLite_TestSDK.Utilities;
using System;
using System.Data.SqlClient;

namespace ESLite_TestSDK
{
    public class truncateAllData
    {
        public void Execute()
        {
            //Truncate All Service Schedule
            TruncateTable("[ESLiteTest].[dbo].[ZWESServiceScheduleDetail]");

            //Truncate All Equipment
            TruncateTable("[ESLiteTest].[dbo].[ZWESEquipments]");

            //Trucnate All Daily Inspection Logs
            TruncateTable("[ESLiteTest].[dbo].[ZWESDailyInspectionLog]");

            //Truncate All Work Orders
            TruncateTable("[ESLiteTest].[dbo].[ZWESWorkOrder]");
        }


        private static string GetConnectionString()
        {
            // Create an instance of StringUtilities to access the non-static field
            StringUtilities stringUtilities = new StringUtilities();
            return stringUtilities.connectionString;
        }


        public static void TruncateTable(string tableName)
        {
            string connectionString = GetConnectionString();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = $"TRUNCATE TABLE {tableName}";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                }

                Console.WriteLine($"Table - {tableName} truncated successfully.");
            }
        }

    }
}
