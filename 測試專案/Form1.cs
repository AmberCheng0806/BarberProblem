namespace 測試專案
{
    public partial class Form1 : Form
    {
        TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>(false);

        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            baberStatusLab.Text = "睡覺";
            await taskCompletionSource.Task;
            baberStatusLab.Text = "起床";

        }


        private void button1_Click(object sender, EventArgs e)
        {
            taskCompletionSource.SetResult(true);
        }


    }
}
