namespace WFA25102001;

public partial class FrmCatchMe : Form
{
    public FrmCatchMe()
    {
        InitializeComponent();
        btnWin.Click += BtnWinClick;
        btnWin.MouseEnter += BtnWinMouseEnter;

    }

    private void BtnWinMouseEnter(object? sender, EventArgs e)
    {
        btnWin.Size = new()
        {
            Width = Random.Shared.Next(150, 450),
            Height = Random.Shared.Next(50, 150),
        };

        btnWin.Location = new()
        {
            X = Random.Shared.Next(pnlMain.Width - btnWin.Width),
            Y = Random.Shared.Next(pnlMain.Height - btnWin.Height),
        };

        btnWin.BackColor = Color.FromArgb(
            red: Random.Shared.Next(256),
            green: Random.Shared.Next(256),
            blue: Random.Shared.Next(256));

        btnWin.ForeColor = Color.FromArgb(
            red: Random.Shared.Next(256),
            green: Random.Shared.Next(256),
            blue: Random.Shared.Next(256));

        pnlMain.BackColor = Color.FromArgb(
            red: Random.Shared.Next(256),
            green: Random.Shared.Next(256),
            blue: Random.Shared.Next(256));

        this.BackColor = Color.FromArgb(
            red: Random.Shared.Next(256),
            green: Random.Shared.Next(256),
            blue: Random.Shared.Next(256));
    }

    private void BtnWinClick(object? sender, EventArgs e)
    {
        MessageBox.Show(
            caption: "GYÕZELEM!",
            text: "Nyertél!");
        Application.Exit();
    }
}
