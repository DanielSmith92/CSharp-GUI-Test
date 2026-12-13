# Code- und Syntaxerklärung

Dieses Dokument erläutert die Dateien und grundlegenden Sprachmittel des WPF-Projekts **Personenverwaltung**. Die Oberfläche in `MainWindow.xaml` bleibt unverändert. Die Dateien `Danny.cs`, `StartpunktBegruessung.cs` und `StartpunktRechner.cs` wurden entfernt, weil sie für diese GUI nicht verwendet werden. `Person.cs` bleibt erhalten, da das Fenster diese Klasse für Name, Alter und die Aktionen benötigt.

## Projektstruktur

- `CSharpKomplettkurs.csproj` legt Plattform und Projektoptionen fest.
- `Program.cs` startet die WPF-Anwendung.
- `MainWindow.xaml` beschreibt das Aussehen und die Steuerelemente des Fensters.
- `MainWindow.xaml.cs` verbindet die GUI-Elemente mit ihrer Programmlogik.
- `Person.cs` enthält die Daten und Operationen der verwalteten Person.

## `CSharpKomplettkurs.csproj` – Projekteinstellungen

Die Projektdatei ist XML. Elemente stehen in öffnenden und schließenden Tags, zum Beispiel `<PropertyGroup> ... </PropertyGroup>`. Eigenschaften werden als Kindelemente angegeben.

- `OutputType` ist `WinExe`: Das Programm ist eine Windows-Anwendung ohne zusätzliches Konsolenfenster.
- `TargetFramework` ist `net10.0-windows`: Das Projekt verwendet .NET 10 und ist auf Windows ausgelegt.
- `UseWPF` ist `true`: Der Build bindet Windows Presentation Foundation ein.
- `StartupObject` ist `Program`: Die Projekteinstellung legt `Program.Main` explizit als Einstiegspunkt fest, der das GUI-Fenster startet.
- `ImplicitUsings` aktiviert häufig benötigte `using`-Direktiven automatisch.
- `Nullable` aktiviert Nullable-Referenztypen und entsprechende Compilerprüfungen.

Boolesche MSBuild-Werte wie `true` werden in XML als Text zwischen Tags geschrieben.

## `Program.cs` – Anwendungsstart

```csharp
using System.Windows;

public class Program
{
	[STAThread]
	public static void Main()
	{
		var app = new Application();
		app.Run(new MainWindow());
	}
}
```

- `using System.Windows;` bindet den WPF-Namespace ein. Dadurch können `Application` und andere WPF-Typen ohne ihren vollständigen Namespace-Namen verwendet werden.
- `public class Program` deklariert eine öffentlich sichtbare Klasse. Der Klassenrumpf steht zwischen `{` und `}`.
- `[STAThread]` ist ein Attribut. Es markiert den Anwendungsthread als Single-Threaded Apartment, wie es WPF und bestimmte Windows-Komponenten benötigen.
- `public static void Main()` ist der Einstiegspunkt. `public` macht die Methode zugänglich, `static` bedeutet, dass dafür kein `Program`-Objekt erstellt werden muss, und `void` bedeutet, dass sie keinen Wert zurückgibt.
- `var app = new Application();` erstellt ein WPF-Anwendungsobjekt. `var` lässt den Compiler den konkreten Typ (`Application`) aus der rechten Seite ableiten; es bleibt statisch typisiert.
- `app.Run(new MainWindow());` erstellt das Hauptfenster und startet die WPF-Nachrichtenschleife. Diese verarbeitet unter anderem Mausklicks und Fensterereignisse.
- Ein Semikolon `;` beendet in C# die meisten Anweisungen.

## `MainWindow.xaml` – Oberfläche mit XAML

XAML ist eine XML-basierte Beschreibung von Benutzeroberflächen. Ein Element entspricht meist einem GUI-Objekt; Attribute setzen dessen Eigenschaften.

### Fenster und Namespaces

`<Window ...>` ist das Wurzelelement des Fensters. `x:Class="MainWindow"` verbindet das XAML mit der partiellen Klasse `MainWindow` aus `MainWindow.xaml.cs`. Die beiden XML-Namespace-Angaben machen WPF- und XAML-Elemente verfügbar. Eigenschaften wie `Title`, `Width`, `Height` und `WindowStartupLocation` konfigurieren Titel, Größe und Startposition.

### Layout

- `<Grid>` ordnet Inhalte in Zeilen und Spalten an. `Margin="24"` schafft Außenabstand.
- `<Grid.RowDefinitions>` legt Zeilen fest. `Auto` passt eine Zeile an ihren Inhalt an; `*` verwendet den verbleibenden Platz.
- `Grid.Row="1"` platziert ein Element in der zweiten Zeile. Die Indizes beginnen bei null.
- `<Grid.ColumnDefinitions>` und `Grid.Column="1"` funktionieren entsprechend für Spalten.
- `<StackPanel Orientation="Horizontal">` reiht seine Kinder horizontal aneinander.
- `<Border>` zeichnet einen Rahmen um seinen Inhalt; `Background`, `BorderBrush`, `BorderThickness` und `Padding` konfigurieren Darstellung und Innenabstand.

### Steuerelemente und Ereignisse

- `<TextBlock>` zeigt Text an, beispielsweise Beschriftungen und das Ergebnis.
- `<TextBox>` ermöglicht Texteingaben. `x:Name` vergibt einen Namen, über den das Code-behind auf das Element zugreifen kann. So sind `NameTextBox`, `AgeTextBox` und `ErgebnisTextBlock` in der C#-Klasse verfügbar.
- `<Button>` stellt eine Schaltfläche dar. `Content` legt ihre Beschriftung fest.
- Das Attribut `Click="VorstellenButton_Click"` verbindet das Klickereignis mit einer C#-Methode gleichen Namens. Für die anderen Schaltflächen gilt dasselbe.
- Werte in Anführungszeichen sind XAML-Attributwerte. Maße wie `Width`, `Padding` und `Margin` werden in WPF-Einheiten angegeben.

## `MainWindow.xaml.cs` – GUI-Verhalten

### Fensterklasse und Zustand

`public partial class MainWindow : Window` deklariert das Fenster. `partial` bedeutet, dass die vollständige Klasse aus mehreren Teilen besteht: dem handgeschriebenen Code-behind und dem von XAML generierten Code. `: Window` sagt, dass `MainWindow` von der WPF-Fensterklasse erbt.

`private readonly Person _person = new Person("Danny", 30);` hält die Person, die das Fenster bearbeitet. `private` beschränkt den Zugriff auf diese Klasse. `readonly` verhindert, dass das Feld nach seiner Initialisierung auf eine andere `Person`-Referenz gesetzt wird; Eigenschaften des Personenobjekts dürfen weiterhin geändert werden. `new` erstellt das Objekt.

### Konstruktor und Initialisierung

`public MainWindow()` ist der Konstruktor und wird beim Erstellen des Fensters ausgeführt.

1. `InitializeComponent()` lädt die XAML-Oberfläche und initialisiert ihre benannten Steuerelemente. Daher muss dieser Aufruf vor dem Zugriff auf TextBoxen erfolgen.
2. `NameTextBox.Text = _person.Name;` und `AgeTextBox.Text = _person.Alter.ToString();` zeigen die Startwerte der Person an. `Text` ist eine Zeichenkette; `ToString()` wandelt das Alter von `int` in Text um.

### Ereignishandler

Ein Ereignishandler ist eine Methode, die auf ein GUI-Ereignis reagiert. Die Signatur `private void ... (object sender, RoutedEventArgs e)` entspricht dem WPF-Klickereignis: `sender` ist das auslösende Objekt, `e` enthält Ereignisinformationen. In diesen Handlern werden die Parameter nicht weiter benötigt.

- `VorstellenButton_Click` setzt den Text des Ergebnisfelds auf den Rückgabewert von `_person.Vorstellen()`.
- `GeburtstagButton_Click` ruft `_person.Geburtstag()` auf. Diese Methode erhöht das Alter und liefert den Meldungstext zurück. Anschließend wird die Alters-TextBox mit dem neuen Wert aktualisiert.
- `SpeichernButton_Click` liest die Eingaben, prüft sie und übernimmt sie erst nach erfolgreicher Validierung.

### Eingabeprüfung und Kontrollfluss

`string neuerName = NameTextBox.Text.Trim();` entfernt Leerraum am Anfang und Ende der Eingabe. `string.IsNullOrWhiteSpace(neuerName)` erkennt leere Eingaben und Eingaben, die nur aus Leerzeichen bestehen.

`if (...) { ... }` führt den Block nur aus, wenn die Bedingung wahr ist. Bei ungültigem Namen wird eine verständliche Meldung angezeigt; `return` beendet den Handler sofort, sodass ungültige Daten nicht gespeichert werden.

`int.TryParse(AgeTextBox.Text, out int neuesAlter)` versucht, den eingegebenen Text in eine ganze Zahl umzuwandeln. Anders als `Parse` wirft `TryParse` bei ungültigem Text keine Format-Ausnahme, sondern liefert `false`. `out` gibt den konvertierten Wert über `neuesAlter` zurück. Das `||` bedeutet logisches Oder: Die Eingabe wird abgelehnt, wenn sie nicht als Zahl gelesen werden kann **oder** kleiner als null ist.

Nach bestandener Prüfung rufen `_person.NameAendern(neuerName)` und `_person.AlterAendern(neuesAlter)` die Änderungsmethoden des Modells auf. Zuletzt zeigt das Ergebnisfeld die aktualisierte Vorstellung.

## `Person.cs` – Daten und Verhalten

`Person` ist das Modell der verwalteten Person. Es enthält zwei Eigenschaften:

- `public string Name { get; private set; }`
- `public int Alter { get; private set; }`

`public` erlaubt das Lesen der Eigenschaften von außen. `private set` erlaubt das Setzen nur innerhalb der Klasse `Person`. Damit können andere Klassen die Werte abfragen, müssen Änderungen aber über die vorgesehenen Methoden ausführen.

Der Konstruktor `Person(string name, int alter)` wird mit `new Person(...)` aufgerufen. Die Parameter `name` und `alter` initialisieren die Eigenschaften mit `Name = name;` und `Alter = alter;`.

### Methoden und Rückgabewerte

- `public string Vorstellen()` gibt eine formatierte Zeichenkette zurück. Das `$` vor dem String aktiviert String-Interpolation: Ausdrücke in `{}` werden durch ihre Werte ersetzt.
- `public string Geburtstag()` führt mit `Alter++` eine Erhöhung um eins aus und gibt danach einen Text mit dem neuen Alter zurück. `++` erhöht einen numerischen Wert um eins.
- `public void AlterAendern(int neuesAlter)` und `public void NameAendern(string neuerName)` ändern jeweils den passenden Zustand. `void` bedeutet, dass die Methode keinen Wert zurückgibt.

## Ablauf eines typischen Klicks

1. WPF startet `Program.Main` und zeigt `MainWindow` an.
2. Der Fenstertyp lädt seine XAML-Elemente und schreibt die anfänglichen Personendaten in die Eingabefelder.
3. Beim Klick löst WPF den im XAML eingetragenen Ereignishandler aus.
4. Der Handler ruft die passende Methode am `Person`-Objekt auf und aktualisiert die Ergebnisanzeige.

Die GUI verwendet eine einzelne `Person`-Instanz, solange das Fenster geöffnet ist. Es gibt keine Datei- oder Datenbankpersistenz; der Button „Speichern“ übernimmt die Eingaben in dieses Objekt, speichert sie aber nicht dauerhaft auf dem Datenträger.
