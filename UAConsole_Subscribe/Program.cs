/*
OPC Data Client 範例程式 - 訂閱(Subscribe) UA server
說明: 訂閱多個點位, 當資料變動時, client會自動接收到最新資料

請先下載並安裝Data Client 程式開發工具, 在Visual Studio設定好NuGet套件, 便能使用函式庫
執行程式前, 請先重建方案, 套用函式庫

Data Client下載連結
https://www.oneyear.url.tw/index.php/dataclient/menu-dc-download
教學 - 安裝與使用
https://drive.google.com/drive/folders/1BXGkkwC2C9dGUr9k-2GtP7TKYNb1RagY?usp=sharing

程式不能執行? 請別客氣讓我協助您!
-- Kepware OPC專精 壹年資訊 --
侯奕年 Derek
Line ID:oneyear
0932 832 233
www.oneyear.url.tw
derekhou@oneyear.url.tw
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Threading;

using OpcLabs.EasyOpc.UA;
using OpcLabs.EasyOpc.UA.OperationModel;

namespace UAConsole_Subscribe
{
    class Program
    {
        static void Main(string[] args)
        {
            //var endpointDescriptor = new UAEndpointDescriptor();
            //endpointDescriptor = "opc.tcp://127.0.0.1:49380";  //UA server的URL
            
            /*
            //設定帳號、憑證、加密, 若UA server有設定加密連線, 便需設定
            endpointDescriptor.EndpointSelectionPolicy = new OpcLabs.EasyOpc.UA.Engine.UAEndpointSelectionPolicy(OpcLabs.EasyOpc.UA.Engine.UAMessageSecurityModes.SecuritySignAndEncrypt, "http://opcfoundation.org/UA/SecurityPolicy#Basic128Rsa15");  //指定security policy
            endpointDescriptor.UserIdentity = new OpcLabs.BaseLib.IdentityModel.User.UserIdentity(OpcLabs.BaseLib.IdentityModel.User.UserIdentity.CreateUserNameIdentity("test", "11111111111111"));  //當UA server需要帳號登入時(不允許Anonymous連線時), 需設定UserIdentity, 設定帳號密碼
            */

            EasyUAClient.SharedParameters.EngineParameters.CertificateAcceptancePolicy.AcceptAnyCertificate = true;  //自動信任server的憑證

            var UAClient = new EasyUAClient(); //建立client實例
            UAClient.DataChangeNotification += DataChangeNotification; //註冊事件

            Console.WriteLine("開始訂閱tag資料" + "第一次連接需數秒鐘, 請稍等...");
            
            UAClient.SubscribeMultipleMonitoredItems(new[]
                {
                    new UAMonitoredItemArguments(null, "opc.tcp://127.0.0.1:49380", "ns=2;s=Channel1.Device1.Tag1", 1000),
                    new UAMonitoredItemArguments(null, "opc.tcp://127.0.0.1:49380", "ns=2;s=Channel1.Device1.Tag2", 1000),
                    /*new UAMonitoredItemArguments(null, "opc.tcp://127.0.0.1:49380", "ns=2;s=Modbus.Device1.tag1", 1000),
                    new UAMonitoredItemArguments(null, "opc.tcp://127.0.0.1:49380", "ns=2;s=Modbus.Device1.tag2", 1000),
                    new UAMonitoredItemArguments(null, "opc.tcp://127.0.0.1:49380", "ns=2;s=Modbus.Device1.tag3", 1000)*/
                });

            Console.WriteLine("接收新資料, 持續60秒");
            System.Threading.Thread.Sleep(10 * 6000);
            Console.WriteLine("結束");
        }

        //資料變更事件
        static void DataChangeNotification(object sender, EasyUADataChangeNotificationEventArgs e)
        {
            //顯示資料
            if (e.Succeeded)
                Console.WriteLine("接收到新資料:" + " Name:" + e.Arguments.NodeDescriptor.NodeId.ToString() + " Value:" + e.AttributeData.Value + " Time:" + e.AttributeData.ServerTimestamp.ToString() + " Quality:" + e.AttributeData.StatusCode.ToString());
            else
                Console.WriteLine($"{e.Arguments.NodeDescriptor} *** Failure: {e.ErrorMessageBrief}");
        }
    }
}
