using System;

internal class Cruise
{
    public DateOnly Datum { get; set; }
    public string Jarat { get; set; }
    public string Kikoto { get; set; }
    public double Tav_km { get; set; }
    public int Ido_perc { get; set; }
    public int Utasok { get; set; }
    public string Kapitany { get; set; }

    public override string ToString() =>
       $"\tDátum: {Datum}\n" +
       $"\tJárat: {Jarat}\n" +
       $"\tKikötő: {Kikoto}\n" +
       $"\tTáv kilométerben: {Tav_km}\n" +
       $"\tIdő percben: {Ido_perc}\n" +
       $"\tUtasok száma: {Utasok}\n" +
       $"\tKapitány neve: {Kapitany}\n";

}
