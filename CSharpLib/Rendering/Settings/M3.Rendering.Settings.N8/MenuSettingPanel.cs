using M3.Management;
using M3.Rendering.Ordering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;

namespace M3.Rendering.Settings
{
    public class MenuSettingPanel : ManagementPanel
    {
        private StackPanel fSummaryContent;
        private StackPanel fDetailsContent;
        private KeyPadMode fAuthorizedLevel;

        public MenuSettingPanel(Window aMain, KeyPadMode authorizedLevel, RoutedEventHandler aDashboardHandler) : base(aMain, aDashboardHandler)
        {
            fSummaryContent = new StackPanel();
            fDetailsContent = new StackPanel();
            fAuthorizedLevel = authorizedLevel;
        }

        public override void DoRender()
        {
            ManagementContentPanel.Children.Clear();
            fSummaryContent.Children.Clear();


            MenuSettings emSetting = new MenuSettings(ManagementDetails, ManagementContentPanel);
            var contents = emSetting.Rendering();

            ManagementContentPanel.Children.Add(contents);
        }
    }
}
