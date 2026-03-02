using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Gui;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OurTools
{
    public class Init : IEplAddIn
    {
        public bool OnExit()
        {
            return true;
        }

        public bool OnInit()
        {
            return true;
        }

        public bool OnInitGui()
        {
            Menu menu = new Menu();
            var menuID = menu.AddMainMenu
                (
                "生产工具",
                Menu.MainMenuName.eMainMenuHelp,
                "导出连接列表",
                "ExportConDoc",
                "StatusText",
                0
                );
            return true;
        }

        public bool OnRegister(ref bool bLoadOnStart)
        {
            return true;
        }

        public bool OnUnregister()
        {
            return true;
        }
    }
}
