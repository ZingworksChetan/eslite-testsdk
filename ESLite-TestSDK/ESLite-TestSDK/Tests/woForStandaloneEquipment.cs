using Core.Core.Browser;
using Core.Log;
using Core.Login;
using Core.TestExecution;
using ESLite_TestSDK.Extensions;
using ESLite_TestSDK.Utilities;
using NUnit.Framework;
using System;

namespace ESLite_TestSDK.Tests
{
    public class WoForStandaloneEquipment
    {
        private readonly Equipment eq = new Equipment();
        private readonly StringUtilities su = new StringUtilities();
        private readonly DailyInspLogsExt dailyInspLogs = new DailyInspLogsExt();
        private readonly WorkOrderExt wo = new WorkOrderExt();
        private readonly WindowManager windowManager = new WindowManager();

        private int cumulativeUsage = 0;

        public void StandaloneEquipmentWO()
        {
            using (TestExecution.CreateGroup("Standalone Equipment Work Order"))
            {
                using (TestExecution.CreateTestStepGroup("Creating Equipment for type 'Standalone'"))
                {
                    eq.CreateMeteredTypeEquipment(su.standaloneEquipment, su.standaloneEqpmDescription, su.standaloneEqpmBarcode, su.typeMeter, su.cleaningItem, su.itemUnit);
                    eq.EnterStandaloneEquipmentDetails(su.standaloneMethod, Convert.ToInt32(su.standaloneServiceInterval), Convert.ToInt32(su.standaloneNotifyAt));
                    eq.SaveEquipment();
                }
            }

            using (TestExecution.CreateTestStepGroup("Verify Equipment Details for Inspection Logs"))
            {
                dailyInspLogs.OpenScreen();
                dailyInspLogs.ToolBar.Insert.Click();
                dailyInspLogs.logsForm.Barcode.Type(su.standaloneEqpmBarcode);

                //Checking Correct Equipment 'Description'
                String actualDescription = dailyInspLogs.logsForm.Description.GetValue();
                String expectedDescription = su.standaloneEqpmDescription;
                Assert.That(actualDescription, Is.EqualTo(expectedDescription), "Standalone Equipment Description is not populated correctly in Daily Inspection Logs form");

                //Checking Correct 'Service Schedule Type'
                String actualServiceScheduleType = dailyInspLogs.logsForm.ServiceScheduleType.GetValue();
                String expectedServiceScheduleType = su.typeMeter;
                Assert.That(actualServiceScheduleType, Is.EqualTo(expectedServiceScheduleType), "Standalone Equipment 'Service Schedule Type' is not populated correctly in Daily Inspection Logs form, Expected 'Metered'");

                // Checking Correct Service Schedule Item
                String actualServiceScheduleItem = dailyInspLogs.logsForm.ServiceScheduleItem.GetValue();
                String expectedServiceScheduleItem = su.cleaningItem;
                Assert.That(actualServiceScheduleItem, Is.EqualTo(expectedServiceScheduleItem), "Standalone Equipment 'Service Schedule Item' is not populated correctly in Daily Inspection Logs form");

                //Checking Correct Usage Calculation Method
                String actualUsageCalculationMethod = dailyInspLogs.logsForm.UsageCalculationMethod.GetValue();
                String expectedUsageCalculationMethod = su.standaloneMethod;
                Assert.That(actualUsageCalculationMethod, Is.EqualTo(expectedUsageCalculationMethod), "Standalone Equipment 'Usage Calculation Method' is not populated correctly in Daily Inspection Logs form, Expected 'Standalone (Count)'");

                //Checking Correct Units of Metering`
                String actualUnitsOfMetering = dailyInspLogs.logsForm.UnitsOfMetering.GetValue();
                String expectedUnitsOfMetering = su.itemUnit;
                Assert.That(actualUnitsOfMetering, Is.EqualTo(expectedUnitsOfMetering), "Standalone Equipment 'Units of Metering' is not populated correctly in Daily Inspection Logs form, Expected 'ITEM'");
            }

            using (TestExecution.CreateTestCaseGroup("Daily Inspection for Standalone Equipment"))
            {
                int serviceInterval = int.Parse(su.standaloneServiceInterval);    // 1000
                int notifyAt = int.Parse(su.standaloneNotifyAt);   // 50

                int threshold = serviceInterval - notifyAt;     // 950    Formula to calculate threshold value

                int[] values = { 200, 500, 251};

                //int cumulativeUsage = 0;

                foreach (int value in values)
                {

                    cumulativeUsage += value;

                    //dailyInspLogs.OpenScreen();
                    dailyInspLogs.logsForm.Barcode.Type(su.standaloneEqpmBarcode);
                    dailyInspLogs.logsForm.ActualUsageToday.Type(value);
                    dailyInspLogs.ToolBar.Save.Click();

                    bool isWOEnabled = dailyInspLogs.ToolBar.ViewWorkOrder.IsEnabled();

                    if (cumulativeUsage >= threshold)
                    {
                        Assert.That(isWOEnabled,
                                    Is.True,
                                    $"WO should be created when usage is {cumulativeUsage}"
                                    );

                        Log.Information($"✅ Work Order Button visible for {cumulativeUsage}");
                        dailyInspLogs.ToolBar.ViewWorkOrder.Click();
                    }
                    else
                    {
                        Assert.That(isWOEnabled,
                                    Is.False,
                                    $"WO should not be created when usage is {cumulativeUsage}"
                                    );
                        Log.Information($"❌ Work Order Button not visible for {cumulativeUsage}");
                        dailyInspLogs.ToolBar.Insert.Click();
                    }
                }
            }

            using (TestExecution.CreateTestStepGroup("Verify Work Order for standalone Equipment"))
            {
                //Browser.WebDriver.SwitchTo().Window(Browser.WebDriver.WindowHandles[1]);  //Change browser tab of chrome
                windowManager.SwitchToNewTab();  //Switch to newly opened WO tab

                wo.ToolBar.RemoveHold.IsEnabled();   //Verifying that 'Remove Hold' button

                //Verifying that WO is created for correct Barcode
                String actualBarcode = wo.workOrder.Barcode.GetValue().ToString().Trim();
                String expectedBarcode = su.standaloneEqpmBarcode;
                Assert.That(actualBarcode, Is.EqualTo(expectedBarcode), "Work Order is not created for correct equipment, Expected Equipment: " + su.standaloneEquipment);

                //Verifying that WO is created with correct Service Schedule Item
                String actualServiceScheduleItem = wo.workOrder.ServiceScheduleItem.GetValue().ToString().Trim();
                String expectedServiceScheduleItem = su.cleaningItem;
                Assert.That(actualServiceScheduleItem, Is.EqualTo(expectedServiceScheduleItem), "Work Order is not created with correct Service Schedule Item, Expected: " + su.cleaningItem);

                //Verifying that WO is created with correct Units of Metering
                String actualUnitsOfMetering = wo.workOrder.UnitsOfMetering.GetValue().ToString().Trim();
                String expectedUnitsOfMetering = su.itemUnit;
                Assert.That(actualUnitsOfMetering, Is.EqualTo(expectedUnitsOfMetering), "Work Order is not created with correct Units of Metering, Expected: " + su.itemUnit);

                //Verify that Actual Reading at the time of WO creation is correct
                decimal actualUsage = Convert.ToDecimal(wo.workOrder.ActualUsage.GetValue().ToString().Replace(",", ""));
                int expectedUsage = cumulativeUsage; // Threshold value for WO creation is 950, so expected usage should be 951 or above
                Assert.That(actualUsage, Is.EqualTo(expectedUsage), "Work Order is not created with correct Actual Reading for Linear Equipment");

                Log.Screenshot();
                Log.Information($"Work Order number is {wo.workOrder.ZWESWorkOrderNbr.GetValue()}");
                //Browser.WebDriver.Close();   //Closing the WO tab
                windowManager.CloseCurrentTabAndSwitchBack();  //Closing WO tab and switching back to Daily Inspection Logs tab
            }
        }
    }
}
