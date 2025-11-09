using UnityEngine;

public static class GameFormulas
{
    // Controlla se l'elemento dell'attacco è uguale alla weakness del difensore
    public static bool HasElementAdvantage(ELEMENT attackElement, Hero defender)
    {
        return attackElement == defender.Weakness;
    }

    // Controlla se l'elemento dell'attacco è uguale alla resistenza del difensore
    public static bool HasElementDisadvantage(ELEMENT attackElement, Hero defender)
    {
        return attackElement == defender.Resistance;
    }

    // Calcola il modificatore elementale del danno (1.5f se vantaggio, 0.5f se svantaggio, altrimenti 1f)
    public static float EvaluateElementalModifier(ELEMENT attackElement, Hero defender)
    {
        if (HasElementAdvantage(attackElement, defender))
            return 1.5f;
        if (HasElementDisadvantage(attackElement, defender))
            return 0.5f;

        // Caso neutro, nessun vantaggio o svantaggio
        return 1f;
    }

    public static bool HasHit(Stats attacker, Stats defender)
    {
        // Calcolo base: differenza tra precisione (aim) dell'attaccante e schivata (eva) del difensore
        int hitChance = attacker.aim - defender.eva;

        // Genera numero random tra 0 e 99
        int roll = Random.Range(0, 100);

        // Se il numero casuale è maggiore della probabilità di colpire, l'attacco manca
        if (roll > hitChance)
        {
            Debug.Log("MISS");
            return false;
        }

        return true;
    }

    // Determina se il colpo è critico in base al valore di crt
    public static bool IsCrit(int critValue)
    {
        // Genera numero random tra 0 e 99
        int roll = Random.Range(0, 100);

        // Se il numero casuale è inferiore alla probabilità critica, il colpo è critico
        if (roll < critValue)
        {
            Debug.Log("CRIT");
            return true;
        }

        return false;
    }

    // Calcola il danno totale inflitto da un eroe a un altro
    public static int CalculateDamage(Hero attacker, Hero defender)
    {
        Stats atkTotal = Stats.Sum(attacker.BaseStats, attacker.Weapon.BonusStats);
        Stats defTotal = Stats.Sum(defender.BaseStats, defender.Weapon.BonusStats);

        int defense = (attacker.Weapon.DmgType == Weapon.DAMAGE_TYPE.PHYSICAL) ? defTotal.def : defTotal.res;

        int damage = atkTotal.atk - defense;

        float modifier = EvaluateElementalModifier(attacker.Weapon.Elem, defender);
        damage = Mathf.RoundToInt(damage * modifier);

        if (IsCrit(atkTotal.crt))
            damage *= 2;

        if (damage < 0)
            damage = 0;

        return damage;
    }
}
