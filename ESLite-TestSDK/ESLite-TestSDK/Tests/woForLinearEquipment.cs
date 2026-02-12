using Core.Core.Browser;
using Core.Log;
using Core.Login;
using Core.TestExecution;
using ESLite_TestSDK.Extensions;
using ESLite_TestSDK.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
namespace ESLite_TestSDK.Tests
{
    public class WoForLinearEquipment
    {
        private readonly Equipment eq = new Equipment();
        private readonly StringUtilities su = new StringUtilities();
        private readonly DailyInspLogsExt dailyInspLogs = new DailyInspLogsExt();
        private readonly WorkOrderExt wo = new WorkOrderExt();
        private readonly WindowManager windowManager = new WindowManager();

        public void LinearEquipmentWO()
        {
            String equipmentID;

            using (TestExecution.CreateGroup("Linear Equipment WO"))
            {
                using (TestExecution.CreateTestStepGroup("Creating Equipment for type 'Linear'"))
                {
                    eq.CreateMeteredTypeEquipment(su.linearEquipment, su.linearEqpmDescription, su.linearEqpmBarcode, su.typeMeter, su.cleaningItem, su.itemUnit);
                    eq.EntereLinearEquipmentDetails(su.LinearMethod, Convert.ToInt32(su.linearLastServiceDone), Convert.ToInt32(su.linearServiceInterval), Convert.ToInt32(su.linearNotifyAt));
                    eq.SaveEquipment();
                    equipmentID = eq.GetEquipmentID();
                }

                using (TestExecution.CreateTestStepGroup("Verify Equipment Details for Inspection Logs"))
                {
                    dailyInspLogs.OpenScreen();
                    dailyInspLogs.ToolBar.Insert.Click();
                    dailyInspLogs.logsForm.Barcode.Type(su.linearEqpmBarcode);

                    //Checking Correct Equipment ID
                    //Assert.That(dailyInspLogs.logsForm.EquipmentID.GetValue(), Is.EqualTo(equipmentID), "Linear Equipment ID is not populated correctly in Daily Inspection Logs form");

                    //Checking Correct Equipment 'Description'
                    String actualDescription = dailyInspLogs.logsForm.Description.GetValue().ToString().Trim();
                    String expectedDescription = su.linearEqpmDescription;
                    Assert.That(actualDescription, Is.EqualTo(expectedDescription), "Linear Equipment Description is not populated correctly in Daily Inspection Logs form");

                    //Checking Correct 'Service Schedule Type'
                    String actualServiceScheduleType = dailyInspLogs.logsForm.ServiceScheduleType.GetValue().ToString().Trim();
                    String expectedServiceScheduleType = su.typeMeter;
                    Assert.That(actualServiceScheduleType, Is.EqualTo(expectedServiceScheduleType), "Linear Equipment 'Service Schedule Type' is not populated correctly in Daily Inspection Logs form, Expected 'Metered'");

                    // Checking Correct Service Schedule Item
                    String actualServiceScheduleItem = dailyInspLogs.logsForm.ServiceScheduleItem.GetValue().ToString().Trim();
                    String expectedServiceScheduleItem = su.cleaningItem;
                    Assert.That(actualServiceScheduleItem, Is.EqualTo(expectedServiceScheduleItem), "Linear Equipment 'Service Schedule Item' is not populated correctly in Daily Inspection Logs form");

                    //Checking Correct Usage Calculation Method
                    String actualUsageCalculationMethod = dailyInspLogs.logsForm.UsageCalculationMethod.GetValue().ToString().Trim();
                    String expectedUsageCalculationMethod = su.LinearMethod;
                    Assert.That(actualUsageCalculationMethod, Is.EqualTo(expectedUsageCalculationMethod), "Linear Equipment 'Usage Calculation Method' is not populated correctly in Daily Inspection Logs form, Expect 'Linear'");

                    //Checking Correct Units of Metering`
                    String actualUnitsOfMetering = dailyInspLogs.logsForm.UnitsOfMetering.GetValue().ToString().Trim();
                    String expectedUnitsOfMetering = su.itemUnit;
                    Assert.That(actualUnitsOfMetering, Is.EqualTo(expectedUnitsOfMetering), "Linear Equipment 'Units of Metering' is not populated correctly in Daily Inspection Logs form, Expected 'HOUR'");

                    //Verify that inspection date should be todays date
                    //Assert.That(dailyInspLogs.logsForm.InspectionDate.GetValue(), Is.EqualTo(DateTime.Today), "inspection Date not matched");
                }

                using (TestExecution.CreateTestCaseGroup("Daily Inspection for Linear Equipment"))
                {
                    int lastService = int.Parse(su.linearLastServiceDone);        // 500
                    int serviceInterval = int.Parse(su.linearServiceInterval);    // 1000
                    int notifyAt = int.Parse(su.linearNotifyAt);                  // 50

                    int threshold = lastService + serviceInterval - notifyAt;     // 1450    Formula to calculate threshold value

                    int[] values = { 800, 1200, 1460 };

                    foreach (int value in values)
                    {
                        Log.Information($"Testing for Actual Reading: {value}");
                        dailyInspLogs.logsForm.Barcode.Type(su.linearEqpmBarcode); //EQLI00001
                        dailyInspLogs.logsForm.ActualReadingToday.Type(value);

                        try
                        {
                            dailyInspLogs.ToolBar.Save.Click();
                        }
                        catch (UnhandledAlertException ex)
                        {
                            Console.WriteLine("Alert detected after Save()");
                            throw;
                        }

                        bool isWOEnabled = dailyInspLogs.ToolBar.ViewWorkOrder.IsEnabled();

                        if (value > threshold)
                        {
                            Assert.That(
                                isWOEnabled,
                                Is.True,
                                $"WO should be created when usage is {value}"
                            );

                            Log.Information($"✅ Work Order Button visible for {value}");
                            dailyInspLogs.ToolBar.ViewWorkOrder.Click();
                        }
                        else
                        {
                            Assert.That(
                                isWOEnabled,
                                Is.False,
                                $"WO should NOT be created when usage is {value}"
                            );

                            Log.Information($"❌ Work Order NOT created for {value}");
                            dailyInspLogs.ToolBar.Insert.Click();
                        }
                    }
                }

                using(TestExecution.CreateTestStepGroup("Verify Work Order for Linear Equipment"))
                {
                    //Browser.WebDriver.SwitchTo().Window(Browser.WebDriver.WindowHandles[1]);  //Change browser tab of chrome
                    windowManager.SwitchToNewTab();  //Switch to newly opened WO tab

                    wo.ToolBar.RemoveHold.IsEnabled();   //Verifying that 'Remove Hold' button

                    //Verifying that WO is created for correct equipment
                    Assert.That(wo.workOrder.Barcode.GetValue(), Is.EqualTo(su.linearEqpmBarcode), "Work Order is not created for correct Linear Equipment");

                    //Verifying that WO is created with correct Service Schedule Item
                    Assert.That(wo.workOrder.ServiceScheduleItem.GetValue(), Is.EqualTo(su.cleaningItem), "Work Order is not created with correct Service Schedule Item for Linear Equipment");

                    //Verifying that WO is created with correct Units of Metering
                    Assert.That(wo.workOrder.UnitsOfMetering.GetValue(), Is.EqualTo(su.itemUnit), "Work Order is not created with correct Units of Metering for Linear Equipment");

                    //Verify that Actual Reading at the time of WO creation is correct
                    decimal actualReading = Convert.ToDecimal(wo.workOrder.ActualReading.GetValue().ToString().Replace(",", ""));
                    Assert.That(actualReading, Is.EqualTo(1460m),"Work Order is not created with correct Actual Reading for Linear Equipment");

                    Log.Screenshot();
                    Log.Information($"Work Order number is {wo.workOrder.ZWESWorkOrderNbr.GetValue()}");
                    
                    windowManager.CloseCurrentTabAndSwitchBack();   //Close WO tab and switch back to Daily Insp Logs tab
                }

            }
        }
    }
}