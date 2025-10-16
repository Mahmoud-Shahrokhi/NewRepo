using ArcGIS.Desktop.Framework.Contracts;

internal class RunAppButton : Button
{
    protected override void OnClick()
    {
        // Show FrmMain as a WPF window
        var frmMain = new Extention30.FrmMain();
        frmMain.Show();
    }
}