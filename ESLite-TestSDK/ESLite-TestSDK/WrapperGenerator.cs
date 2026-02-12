using Core.Login;
using Core.TestExecution;
using System;
using System.IO;

namespace ESLite_TestSDK
{
    public class WrapperGenerator
    {
        #region Wrapper Class Genaration
        public void GenerateWrappers()
        {
            //string projectPath = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
            //string wrapperPath = String.Format(projectPath + @"D:\NAWTESTSDK\IPC\Tests\Tests\Out");
            ClassGenerator.ClassGenerator WG = new ClassGenerator.ClassGenerator(@"D:\AcumaticaERP\ESLiteTest", @"D:\ESLite-TestSDK\ESLite-TestSDK\ESLite-TestSDK\Wrappers");
            WG.Username = "admin";
            WG.Namespace = "ESLite_TestSDK.Wrappers";

            WG.Run("ZWES2020,ZWES3010");
            //   //  WG.Run("NW100000,IN202500,IN202000,PO101000,SO301000,SO101000,PO505000,FS300100,FS300200,PO302000,SO302000,SO303000");
        }
        #endregion

    }
}
