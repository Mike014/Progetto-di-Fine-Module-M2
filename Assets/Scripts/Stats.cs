using UnityEngine;

// Utilizzo di System.Serializable per renderlo visibile e salvabile nell'Inspector
[System.Serializable]
public struct Stats                      
{
    // Variabili intere pubbliche
    public int atk, def, res, spd, crt, aim, eva;

    // Costruttore che assegna tutti i valori
    public Stats(int atk, int def, int res, int spd, int crt, int aim, int eva)
    {
        this.atk = atk;
        this.def = def;
        this.res = res;
        this.spd = spd;
        this.crt = crt;
        this.aim = aim;
        this.eva = eva;
    }
    
    // funzione statica che somma due Stats e restituisce un nuovo Stats
    public static Stats Sum(Stats a, Stats b)
    {
        return new Stats(
            a.atk + b.atk,
            a.def + b.def,
            a.res + b.res,
            a.spd + b.spd,
            a.crt + b.crt,
            a.aim + b.aim,
            a.eva + b.eva
        );
    }

}