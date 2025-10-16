using ArcGIS.Desktop.Framework.Controls;
using System.Windows;

namespace Extention30
{
    internal class NetworkComponentsButton : ArcGIS.Desktop.Framework.Contracts.Button
    {
        protected override void OnClick()
        {
            // Show the FrmMain window on the UI thread
            var window = new FrmMain();
            window.Show();
        }
    }
}