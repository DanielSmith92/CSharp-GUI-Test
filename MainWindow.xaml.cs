using System.Windows;

public partial class MainWindow : Window
{
    private readonly Person _person = new Person("Danny", 30);

    public MainWindow()
    {
        InitializeComponent();
        NameTextBox.Text = _person.Name;
        AgeTextBox.Text = _person.Alter.ToString();
    }

    private void VorstellenButton_Click(object sender, RoutedEventArgs e)
    {
        ErgebnisTextBlock.Text = _person.Vorstellen();
    }

    private void GeburtstagButton_Click(object sender, RoutedEventArgs e)
    {
        ErgebnisTextBlock.Text = _person.Geburtstag();
        AgeTextBox.Text = _person.Alter.ToString();
    }

    private void SpeichernButton_Click(object sender, RoutedEventArgs e)
    {
        string neuerName = NameTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(neuerName))
        {
            ErgebnisTextBlock.Text = "Bitte einen Namen eingeben.";
            return;
        }

        if (!int.TryParse(AgeTextBox.Text, out int neuesAlter) || neuesAlter < 0)
        {
            ErgebnisTextBlock.Text = "Bitte ein gültiges Alter eingeben.";
            return;
        }

        _person.NameAendern(neuerName);
        _person.AlterAendern(neuesAlter);
        ErgebnisTextBlock.Text = _person.Vorstellen();
    }
}
