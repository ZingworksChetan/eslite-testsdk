using ESLite_TestSDK.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESLite_TestSDK.Extensions
{
    public class EquipmentFormExt : ZWES2010_ZWESEquipmentMaint
    {
        public c_equipment_form equipmentForm => Equipment_form;
        public c_currentequipment_tab generalTab => CurrentEquipment_tab;
        public c_serviceschedules_cstformview7 serviceSchedule => ServiceSchedules_CstFormView7;


    }
}
