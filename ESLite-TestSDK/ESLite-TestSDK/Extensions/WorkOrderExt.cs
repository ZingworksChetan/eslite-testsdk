using ESLite_TestSDK.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESLite_TestSDK.Extensions
{
    public class WorkOrderExt : ZWES3010_ZWESWorkOrderMaint
    {
        public c_masterview_form workOrder => MasterView_form;
    }
}
