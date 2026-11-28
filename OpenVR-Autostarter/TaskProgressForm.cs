namespace OpenVR_Autostarter;

public partial class TaskProgressForm : Form
{
    public TaskProgressForm()
    {
        InitializeComponent();
    }

    public void SetInfoText(string text)
    {
        labelInfoText.Text = text;
    }
}