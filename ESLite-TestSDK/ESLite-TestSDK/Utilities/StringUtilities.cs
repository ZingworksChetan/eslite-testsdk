using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESLite_TestSDK.Utilities
{
    public class StringUtilities
    {
        //Scenario 1: Linear Equipment WO Details
        public String linearEquipment = "EQLI00001";
        public String linearEqpmDescription = "Linear Equipment WO - 1";
        public String linearEqpmBarcode = "EQLI00001";
        public String linearLastServiceDone = "500";
        public String linearServiceInterval= "1000";
        public String linearNotifyAt = "50";


        //Scenario 2: Standalone Equipment WO Details
        public String standaloneEquipment = "EQST00001";
        public String standaloneEqpmDescription = "Standalone Equipment WO - 1";
        public String standaloneEqpmBarcode = "EQST00001";
        public String standaloneServiceInterval = "1000";
        public String standaloneNotifyAt = "50";

        //Scenario 3: Reverse Equipment WO Details
        public String reverseEquipment = "EQRE00001";
        public String reverseEqpmDescription = "Reverse Equipment WO - 1";
        public String reverseEqpmBarcode = "EQRE00001";
        public String reverseInitialReading = "1000";
        public String reverseServiceInterval = "50";
        public String reverseNotifyAt = "100";

        //Service Schedule Metering Type
        public String typeMeter = "Metered";
        public String typeCalendar = "Calendar";

        //Service Schedule Item
        public String cleaningItem = "Cleaning";
        public String chargingItem = "Charging";

        //Unites Of Metering
        //public String hoursUnit = "HOUR";
        //public String bottleUnit = "BOTTLE";
        public String itemUnit = "ITEM";

        //Usage Calculation Method
        public String LinearMethod = "Linear";
        public String standaloneMethod = "Standalone (Count)";
        public String reverseMethod = "Reverse";

        //Service Types
        public String repetableService = "Repetable Service";
        public String oneTimeService = "One Time Service";

        //SQL Connection String
        public String connectionString = @"Data Source=Chetan\SQLEXPRESS;Initial Catalog=ESLiteTest;Integrated Security=True;Encrypt=False;TrustServerCertificate=False";
    }

}
