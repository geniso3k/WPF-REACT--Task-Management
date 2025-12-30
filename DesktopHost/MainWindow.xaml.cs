using System;
using System.Windows;
using System.Text.Json;
using System.IO;


namespace DesktopHost
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly TasksService _tasksService = new TasksService();
        public MainWindow()
{
    InitializeComponent();

    Loaded += async (_, _) =>
    {
        await WebView.EnsureCoreWebView2Async();

        // S'abonner APRÈS la navigation
        WebView.NavigationCompleted += (_, __) =>
        {
            MessageBox.Show("Navigation OK, écoute active");

            WebView.CoreWebView2.WebMessageReceived += onWebMessageReceived;
        };

        WebView.Source = new Uri("http://localhost:5173");
    };
}


        public void onWebMessageReceived(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs e)
        {
            var json = e.WebMessageAsJson;
            var messageRecu = JsonSerializer.Deserialize<Message>(json);

            Message message = new Message
            {
                Type = "ERROR",
                Texte = "Type inconnu"
            };

            var tasks = _tasksService.LoadTasks();
            if (messageRecu == null) return;
            switch (messageRecu.Type)
            {
                case "LoadTasks":

                    message = new Message
                    {
                        Type = "LoadTasks",
                        Texte = tasks
                    };
                    break;
                case "addTasks":
                    
                    _tasksService.addTasks(messageRecu.Texte.ToString());
                    tasks = _tasksService.LoadTasks();
                    message = new Message
                    {
                        Type = "LoadTasks",
                        Texte = tasks
                    };
                    break;
                case "deleteTask":
                    _tasksService.DeleteTask(messageRecu.Texte.ToString());
                    tasks = _tasksService.LoadTasks();
                    message = new Message
                    {
                        Type = "LoadTasks",
                        Texte = tasks
                    };
                    break;
            }



            

            WebView.CoreWebView2.PostWebMessageAsJson(
                
                    JsonSerializer.Serialize(message)

                );
        }

       
    }
}