class Quizvraag
{
    internal string vraag;
    internal string antwoord;


    internal quizvraag(string vraag, string antwoord)
    {
        this.vraag = vraag;
        this.antwoord = antwoord;
    }

    private void Run()
    {
        Quizvraag quizvraag = new Quizvraag("Hier komt de vraag", "Hier komt het antwoord");
    }
}

class quizvraagantwoorden
{
    internal quizvraag vraag;
    internal bool goed;
}