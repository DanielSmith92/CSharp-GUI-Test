public class Person
{
    public string Name { get; private set; }
    public int Alter { get; private set; }

    public Person(string name, int alter)
    {
        Name = name;
        Alter = alter;
    }

    public string Vorstellen()
    {
        return $"Hallo, ich bin {Name} und {Alter} Jahre alt.";
    }

    public string Geburtstag()
    {
        Alter++;
        return $"Heute ist mein Geburtstag. Ich bin jetzt {Alter} Jahre alt.";
    }

    public void AlterAendern(int neuesAlter)
    {
        Alter = neuesAlter;
    }

    public void NameAendern(string neuerName)
    {
        Name = neuerName;
    }
}
