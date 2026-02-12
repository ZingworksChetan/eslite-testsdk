using Core.Login;
using Core.TestExecution;
using ESLite_TestSDK.Tests;
using OpenQA.Selenium;
using System;
using System.Linq;

namespace ESLite_TestSDK
{
    class TestRunner
    {
        public class TestCase : Check
        {
            //private SalesOrder salesOrder = new SalesOrder();
            private readonly WrapperGenerator wrapperGenerator = new WrapperGenerator();
            private readonly Equipment equipment = new Equipment();  
            private readonly WoForLinearEquipment WOLinearEqmt = new WoForLinearEquipment();
            private readonly WoForStandaloneEquipment woForStandaloneEquipment = new WoForStandaloneEquipment();
            private readonly WoForReverseEquipment woForReverseEquipment = new WoForReverseEquipment();
            private readonly truncateAllData truncateAllData = new truncateAllData();

            private void RunTest(string testName, Action testMethod)
            {
                try
                {
                    Console.WriteLine($"\nRunning: {testName}");
                    testMethod.Invoke();
                    Console.WriteLine($"Result: PASS");
                }
                        catch (Exception ex)
                {
                    Console.WriteLine($"Result: FAIL - {ex.Message}");
                }
            }
            public override void Execute()
            {
                PxLogin.LoginToDestinationSite();

                //RunTest("Generating Wrappers", wrapperGenerator.GenerateWrappers);    //Uncomment when want to generate Wrappers

                RunTest("Test1 - Verify Auto WO for Linear Equipment", WOLinearEqmt.LinearEquipmentWO);
                RunTest("Test2 - Verify Auto WO for standalone Equipment", woForStandaloneEquipment.StandaloneEquipmentWO);
                RunTest("Test3 - Verify Auto WO for Reverse Equipment", woForReverseEquipment.ReverseEquipmentWO);

                //RunTest("Truncate All Data", truncateAllData.Execute);

            }
        }
    }
}