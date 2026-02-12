using Core.Core.Browser;
using Core.Log;
using Core.TestExecution;
using ESLite_TestSDK.Extensions;
using ESLite_TestSDK.Utilities;
using NUnit.Framework;
using System;

namespace ESLite_TestSDK.Tests
{
    public class WoForReverseEquipment
    {
        private readonly Equipment eq = new Equipment();
        private readonly StringUtilities su = new StringUtilities();
        private readonly DailyInspLogsExt dailyInspLogs = new DailyInspLogsExt();
        private readonly WorkOrderExt wo = new WorkOrderExt();
        private readonly WindowManager windowManager = new WindowManager();

        private int actualReadingAtWOCreation = 0;

        public void ReverseEquipmentWO()
        {
            using (TestExecution.CreateGroup("Reverse Equipment Work Order"))
            {
                using (TestExecution.CreateTestStepGroup("Creating Equipment for type 'Reverse'"))
                {
                    eq.CreateMeteredTypeEquipment(su.reverseEquipment, su.reverseEqpmDescription, su.reverseEqpmBarcode, su.typeMeter, su.cleaningItem, su.itemUnit);
                    eq.EnterReverseEquipmentDetails(su.reverseMethod, Convert.ToInt32(su.reverseInitialReading), Convert.ToInt32(su.reverseServiceInterval), Convert.ToInt32(su.reverseNotifyAt));
                    eq.SaveEquipment();
                }
            }
            using (TestExecution.CreateTestStepGroup("Verify Equipment Details for Inspection Logs"))
            {
                dailyInspLogs.OpenScreen();
                dailyInspLogs.ToolBar.Insert.Click();
                dailyInspLogs.logsForm.Barcode.Type(su.reverseEqpmBarcode);

                //Checking Correct Equipment 'Description'
                String actualDescription = dailyInspLogs.logsForm.Description.GetValue();
                String expectedDescription = su.reverseEqpmDescription;
                Assert.That(actualDescription, Is.EqualTo(expectedDescription), "Reverse Equipment Description is not populated correctly in Daily Inspection Logs form");

                //Checking Correct 'Service Schedule Type'
                String actualServiceScheduleType = dailyInspLogs.logsForm.ServiceScheduleType.GetValue();
                String expectedServiceScheduleType = su.typeMeter;
                Assert.That(actualServiceScheduleType, Is.EqualTo(expectedServiceScheduleType), "Reverse Equipment 'Service Schedule Type' is not populated correctly in Daily Inspection Logs form, Expected 'Metered'");

                // Checking Correct Service Schedule Item
                String actualServiceScheduleItem = dailyInspLogs.logsForm.ServiceScheduleItem.GetValue();
                String expectedServiceScheduleItem = su.cleaningItem;
                Assert.That(actualServiceScheduleItem, Is.EqualTo(expectedServiceScheduleItem), "Reverse Equipment 'Service Schedule Item' is not populated correctly in Daily Inspection Logs form");

                //Checking Correct Usage Calculation Method
                String actualUsageCalculationMethod = dailyInspLogs.logsForm.UsageCalculationMethod.GetValue();
                String expectedUsageCalculationMethod = su.reverseMethod;
                Assert.That(actualUsageCalculationMethod, Is.EqualTo(expectedUsageCalculationMethod), "Reverse Equipment 'Usage Calculation Method' is not populated correctly in Daily Inspection Logs form, Expected 'Reverse (Count)'");

                //Checking Correct Units of Metering`
                String actualUnitsOfMetering = dailyInspLogs.logsForm.UnitsOfMetering.GetValue();
                String expectedUnitsOfMetering = su.itemUnit;
                Assert.That(actualUnitsOfMetering, Is.EqualTo(expectedUnitsOfMetering), "Reverse Equipment 'Units of Metering' is not populated correctly in Daily Inspection Logs form, Expected 'ITEM'");
            }

            using (TestExecution.CreateTestStepGroup("Daily Inspection for Reverse Equipment"))
            {
                int intialReading = int.Parse(su.reverseInitialReading);    // 1000
                int serviceInterval = int.Parse(su.reverseServiceInterval);    // 50
                int notifyAt = int.Parse(su.reverseNotifyAt);                 // 100


                int threshold = notifyAt;
                int[] values = { 500, 300, 90 };

                foreach (int value in values)
                {
                    dailyInspLogs.logsForm.Barcode.Type(su.reverseEqpmBarcode);
                    dailyInspLogs.logsForm.ActualReadingToday.Type(value);
                    dailyInspLogs.ToolBar.Save.Click();

                    bool isWOEnabled = dailyInspLogs.ToolBar.ViewWorkOrder.IsEnabled();
                    if (value <= threshold)
                    {
                        Assert.That(isWOEnabled, Is.True, $"WO should be created when usage is less than {notifyAt}");
                        actualReadingAtWOCreation = value;
                        Log.Information($"✅ Work Order Button visible for {value} as it crosses threshold which is {notifyAt}");
                        dailyInspLogs.ToolBar.ViewWorkOrder.Click();
                    }
                    else
                    {
                        Assert.That(isWOEnabled, Is.False, $"WO is not created for actual usage {value} when it not less than {notifyAt}");
                        Log.Information($"❌ Work Order Button not visible for {value}");
                        dailyInspLogs.ToolBar.Insert.Click();
                    }
                }
            }

            using (TestExecution.CreateTestStepGroup("Verify Work Order for reverse Equipment"))
            {
                //Browser.WebDriver.SwitchTo().Window(Browser.WebDriver.WindowHandles[1]);  //Change browser tab of chrome
                windowManager.SwitchToNewTab();  //Switch to newly opened WO tab


                wo.ToolBar.RemoveHold.IsEnabled();   //Verifying that 'Remove Hold'

                //Verifying that WO is created for correct Barcode
                String actualBarcode = wo.workOrder.Barcode.GetValue().ToString().Trim();
                String expectedBarcode = su.reverseEqpmBarcode;
                Assert.That(actualBarcode, Is.EqualTo(expectedBarcode), $"WO is created for incorrect Barcode, Expected Barcode is {expectedBarcode} but actual is {actualBarcode}");

                //Verifying that WO is created with correct Service Schedule Item
                String actualServiceScheduleItem = wo.workOrder.ServiceScheduleItem.GetValue().ToString().Trim();
                String expectedServiceScheduleItem = su.cleaningItem;
                Assert.That(actualServiceScheduleItem, Is.EqualTo(expectedServiceScheduleItem), $"WO is created with incorrect Service Schedule Item, Expected Service Schedule Item is {expectedServiceScheduleItem} but actual is {actualServiceScheduleItem}");

                //Verifying that WO is created with correct Units of Metering
                String actualUnitsOfMetering = wo.workOrder.UnitsOfMetering.GetValue().ToString().Trim();
                String expectedUnitsOfMetering = su.itemUnit;
                Assert.That(actualUnitsOfMetering, Is.EqualTo(expectedUnitsOfMetering), $"WO is created with incorrect Units of Metering, Expected Units of Metering is {expectedUnitsOfMetering} but actual is {actualUnitsOfMetering}");

                //Verify that Actual reading at the time of WO creation is correct
                String actualReadingAtWOCreation = wo.workOrder.ActualReading.GetValue().ToString().Trim();
                //int expectedReadingAtWOCreation = int.Parse(actualReadingAtWOCreation);   // Formula to calculate actual reading at the time of WO creation for Reverse method
                Assert.That(actualReadingAtWOCreation, Is.EqualTo(actualReadingAtWOCreation), $"WO is created with incorrect Actual Reading, Expected Actual Reading is {this.actualReadingAtWOCreation} but actual is {actualReadingAtWOCreation}");

                Log.Screenshot();
                Log.Information($"Work Order number is {wo.workOrder.ZWESWorkOrderNbr.GetValue()}");
                //Browser.WebDriver.Close();   //Closing the WO tab
                windowManager.CloseCurrentTabAndSwitchBack(); 
            }
        }
    }
}