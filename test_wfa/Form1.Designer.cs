namespace test_wfa;

partial class Form1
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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        button1 = new System.Windows.Forms.Button();
        btn_start = new System.Windows.Forms.Button();
        btn_help = new System.Windows.Forms.Button();
        SuspendLayout();
        // 
        // button1
        // 
        button1.Location = new System.Drawing.Point(222, 231);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(8, 8);
        button1.TabIndex = 0;
        button1.Text = "button1";
        button1.UseVisualStyleBackColor = true;
        // 
        // btn_start
        // 
        btn_start.Location = new System.Drawing.Point(349, 163);
        btn_start.Name = "btn_start";
        btn_start.Size = new System.Drawing.Size(121, 76);
        btn_start.TabIndex = 1;
        btn_start.Text = "Start";
        btn_start.UseVisualStyleBackColor = true;
        // 
        // btn_help
        // 
        btn_help.Location = new System.Drawing.Point(349, 273);
        btn_help.Name = "btn_help";
        btn_help.Size = new System.Drawing.Size(121, 76);
        btn_help.TabIndex = 2;
        btn_help.Text = "Help";
        btn_help.UseVisualStyleBackColor = true;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(btn_help);
        Controls.Add(btn_start);
        Controls.Add(button1);
        Text = "Game Of Generals";
        ResumeLayout(false);
    }

    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Button btn_start;
    private System.Windows.Forms.Button btn_help;

    #endregion
}