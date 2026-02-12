using Core.TestExecution;
using ESLite_TestSDK.Extensions;
using ESLite_TestSDK.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESLite_TestSDK.Tests
{
    public class Equipment
    {
        private readonly EquipmentFormExt EQ = new EquipmentFormExt();

        public void CreateMeteredTypeEquipment(String serialNumber, String description, String barcode, String meteredType, String ServiceItem, String unitsOfMetering)
        {
            EQ.OpenScreen();
            EQ.ToolBar.Insert.Click();
            EQ.equipmentForm.SerialNumber.Type(serialNumber);
            EQ.equipmentForm.Description.Type(description);
            EQ.generalTab.Barcode.Type(barcode);
            EQ.equipmentForm.MeteringRequired.SetTrue();
            EQ.serviceSchedule.IsVisible();
            EQ.serviceSchedule.MeteringType.Select(meteredType);
            EQ.serviceSchedule.ServiceScheduleItemID.Type(ServiceItem);
            EQ.serviceSchedule.UnitsOfMeteringID.Select(unitsOfMetering);
            //EQ.serviceSchedule.ServiceType.Set(ServiceType);
        }

        // Entering service details for Linear method
        public void EntereLinearEquipmentDetails(String usageCalculation, int lastServiceDone, int serviceInterval, int notifyAt)
        {
            EQ.serviceSchedule.UsageCalculationMethod.Select(usageCalculation);
            EQ.serviceSchedule.LastServiceDoneAt.Type(lastServiceDone);
            EQ.serviceSchedule.ServiceInterval.Type(serviceInterval);
            EQ.serviceSchedule.Notify.Type(notifyAt);
        }

        //Entering service details for Standalone method
        public void EnterStandaloneEquipmentDetails(String usageCalculation, int serviceInterval, int notifyAt)
        {
            EQ.serviceSchedule.UsageCalculationMethod.Select(usageCalculation);
            EQ.serviceSchedule.ServiceInterval.Type(serviceInterval);
            EQ.serviceSchedule.Notify.Type(notifyAt);
        }

        //Entering service details for Reverse method
        public void EnterReverseEquipmentDetails(String usageCalculation, int initialReading, int serviceInterval, int notifyAt)
        {
            EQ.serviceSchedule.UsageCalculationMethod.Select(usageCalculation);
            EQ.serviceSchedule.InitialReading.Type(initialReading);
            EQ.serviceSchedule.ServiceInterval.Type(serviceInterval);
            EQ.serviceSchedule.Notify.Type(notifyAt);

        }

        //save Equipment record
        public void SaveEquipment()
        {
            EQ.ToolBar.Save.Click();
        }

        public string GetEquipmentID()
        {
            String EquipmentID = EQ.equipmentForm.EquipmentID.GetValue();
            return EquipmentID;
        }
    }
}
