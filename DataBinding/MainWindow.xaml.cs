using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DataBinding;
public partial class MainWindow : Window
{

    Person person = new Person
    {
        Name = "Liza",
        Age = 20
    };
    public MainWindow()
    {
        InitializeComponent();
        this.DataContext = person;
        
    }

    private void Info_Click(object sender, RoutedEventArgs e) {
        MessageBox.Show($"{person.Name} is {person.Age} years old");
    }
}