using System.Diagnostics.Tracing;

namespace test_wfa;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        initiate_buttons();
    }

    void initiate_buttons()
    {
        btn_start.Click += button_click;
        btn_help.Click += button_click;
    }

    void button_click(object sender, EventArgs e)
    {
        var button = sender as Button;

        if (button.Name == "btn_start")
        {
            start_game();
        }

        if (button.Name == "btn_help")
        {
            help_game();
        }
        
    }

    void help_game()
    {
        help_form helpForm = new help_form();

        Hide();
        helpForm.ShowDialog();

        Show();
    }


    void start_game()
    {
        StartForm startForm = new StartForm();

        Hide();
        
        startForm.ShowDialog();
        
        Show();
    }
}