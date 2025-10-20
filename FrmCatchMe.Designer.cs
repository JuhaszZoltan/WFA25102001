namespace WFA25102001
{
    partial class FrmCatchMe
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnWin = new Button();
            pnlMain = new Panel();
            pnlMain.SuspendLayout();
            SuspendLayout();
            // 
            // btnWin
            // 
            btnWin.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            btnWin.Location = new Point(350, 216);
            btnWin.Name = "btnWin";
            btnWin.Size = new Size(142, 45);
            btnWin.TabIndex = 0;
            btnWin.Text = "Click me!";
            btnWin.UseVisualStyleBackColor = true;
            // 
            // pnlMain
            // 
            pnlMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMain.Controls.Add(btnWin);
            pnlMain.Location = new Point(12, 12);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(881, 491);
            pnlMain.TabIndex = 1;
            // 
            // FrmCatchMe
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(905, 515);
            Controls.Add(pnlMain);
            Font = new Font("Segoe UI", 16F);
            Margin = new Padding(5, 6, 5, 6);
            Name = "FrmCatchMe";
            Text = "Catch Me!";
            pnlMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnWin;
        private Panel pnlMain;
    }
}
