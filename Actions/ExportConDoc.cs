using AutoEPLAN.Core.FILE;
using AutoEPLAN.Service;
using AutoEPLAN.Service.FILE.Excel;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.DataModel;
using OurTools.Manager;
using OurTools.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace OurTools.Actions
{
    public class ExportConDoc : IEplAction
    {
        public bool Execute(ActionCallingContext oActionCallingContext)
        {
            string userPath=PathService.GetUserPath();
            Project project = ProjectService.GetCurrent();
            if (project == null || userPath==null) return true;
            ConnectionManager manager = new ConnectionManager();
            var list=manager.GetConnectionList(project);
            if (list.Count < 1)
            {
                GUIService.Box("未找到连接信息","警告");
                return true;   
            }
            Dictionary<string, List<ConnectionItem>> Dic = new Dictionary<string, List<ConnectionItem>>();
            // ========== 分类逻辑实现 ==========
            foreach (var connectionItem in list)
            {
                // 1. 处理线径值：空/空白字符统一归类为"未分类"，并去除首尾空格
                string diameterKey = string.IsNullOrWhiteSpace(connectionItem.Diameter)
                    ? "未分类"
                    : connectionItem.Diameter.Trim();

                // 2. 字典中不存在该线径键时，初始化空列表
                if (!Dic.ContainsKey(diameterKey))
                {
                    Dic.Add(diameterKey, new List<ConnectionItem>());
                }

                // 3. 将当前连接项添加到对应线径的列表中
                Dic[diameterKey].Add(connectionItem);
            }
            // ========== 分类逻辑结束 ==========

            string path = userPath + "\\" + $"导线清单{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.xlsx";
            List<string> sheet = new List<string>();
            List<string> Tit1 = new List<string>() {
                    "源:设备标识符",
                    "源:连接点",
                    "目标:设备标识符",
                    "目标:连接点",
                    "线径",
                    "线色",
                    "线号",
                    "图纸位置",
                    };

            foreach (var item in Dic)
            {
                sheet.Add(item.Key);
            }

            //创建页
            ExcelService.CreateSheets(path, sheet);
            //插入表头
            for (int i = 0; i < sheet.Count; i++)
            {
                ExcelService.InsertSingleRow(path, i, Tit1, 0, 0);
            }
            //插入内容
            int pageNo = -1;
            foreach (var item in Dic.Values)
            {
                pageNo++;
                ExcelService.InsertDataList<ConnectionItem>(path, pageNo, item, 1, 0, false);
                ExcelStyleHandler.SetAutoColumnWidthAndBaseStyle(path, pageNo);
            }
            GUIService.Box("创建成功", "提示");
            return true;
        }

        public void GetActionProperties(ref ActionProperties actionProperties)
        {
            
        }

        public bool OnRegister(ref string Name, ref int Ordinal)
        {
            Name = "ExportConDoc";
            Ordinal = 20;
            return true;
        }
    }
}
