using UnityEngine;

[System.Serializable]
public class Hero
{
    // Variabili di classe
    [SerializeField] private string name;
    [SerializeField] private int hp;
    [SerializeField] private Stats baseStats;
    [SerializeField] private ELEMENT resistance;
    [SerializeField] private ELEMENT weakness;
    [SerializeField] private Weapon weapon;

    // Costruttore per assegnare i valori
    public Hero(string name, int hp, Stats baseStats, ELEMENT resistance, ELEMENT weakness, Weapon weapon)
    {
        this.name = name;
        this.hp = hp;
        this.baseStats = baseStats;
        this.resistance = resistance;
        this.weakness = weakness;
        this.weapon = weapon;
    }

    // Relativi get and set per i valori
    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Hp
    {
        get { return hp; }
        private set { hp = Mathf.Max(0, value); } 
    }

    public Stats BaseStats
    {
        get { return baseStats; }
        set { baseStats = value; }
    }

    public ELEMENT Resistance
    {
        get { return resistance; }
        set { resistance = value; }
    }

    public ELEMENT Weakness
    {
        get { return weakness; }
        set { weakness = value; }
    }

    public Weapon Weapon
    {
        get { return weapon; }
        set { weapon = value; }
    }

    // Funzioni di classe
    public void AddHp(int amount)
    {
        SetHp(hp + amount);
    }


    private void SetHp(int newHp)
    {
        hp = Mathf.Max(0, newHp); 
    }


    public void TakeDamage(int damage)
    {
        AddHp(-damage); 
    }


    public bool IsAlive()
    {
        return hp > 0;
    }
}
