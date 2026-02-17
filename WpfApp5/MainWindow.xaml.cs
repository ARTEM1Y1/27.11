using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp5
{
    public class item : INotifyPropertyChanged
    {
        private string title;
        private bool done;
        public string Title
        {
            get => title;
            set
            {
                if (title != value)
                {
                    title = value;
                    OnPropertyChanged(nameof(title));
                }
            }
        }
        public bool isdone
        {
            get => done;
            set
            {
                if (done != value)
                {
                    done = value;
                    OnPropertyChanged(nameof(done));
                }
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
    public partial class MainWindow : Window
    {
        public ObservableCollection<item> Task { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            Task = new ObservableCollection<item>();
            DataContext = this;
        }
        private void add_clk(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TaskInput.Text))
            {
                Task.Add(new item { Title = TaskInput.Text });
                TaskInput.Clear();
            }
        }

        private void del_clk(object sender, EventArgs e)
        {
            if (list.SelectedItem is item task)
            {
                Task.Remove(task);
            }
        }
    }
}
