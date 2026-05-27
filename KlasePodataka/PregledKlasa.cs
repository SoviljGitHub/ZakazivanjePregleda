using System;

public class PregledKlasa
{
    private int _id;
    private int _pacijentID;
    private int _lekarID;
    private DateTime _datumPregleda;
    private TimeSpan _vremePregleda;
    private string _tipPregleda;
    private string _napomena;

    public int ID
    {
        get { return _id; }
        set { _id = value; }
    }

    public int PacijentID
    {
        get { return _pacijentID; }
        set { _pacijentID = value; }
    }

    public int LekarID
    {
        get { return _lekarID; }
        set { _lekarID = value; }
    }

    public DateTime DatumPregleda
    {
        get { return _datumPregleda; }
        set { _datumPregleda = value; }
    }

    public TimeSpan VremePregleda
    {
        get { return _vremePregleda; }
        set { _vremePregleda = value; }
    }

    public string TipPregleda
    {
        get { return _tipPregleda; }
        set { _tipPregleda = value; }
    }

    public string Napomena
    {
        get { return _napomena; }
        set { _napomena = value; }
    }
}