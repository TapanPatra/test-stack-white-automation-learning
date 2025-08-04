using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestStack.White.UIItems.WindowItems;

namespace OutlookAutomation.Screens
{
    public class BaseScreen
    {
        public Window MainWindow { get; }

        public BaseScreen(Window window)
        {
            MainWindow = window;
        }
    }
}
