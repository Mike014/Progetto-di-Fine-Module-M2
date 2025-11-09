using UnityEngine;

// Componente principale per testare il duello tra due eroi
public class M1ProjectTest : MonoBehaviour
{
    [SerializeField] private Hero a; 
    [SerializeField] private Hero b; 

    // Flag per bloccare il duello quando uno dei due muore
    private bool battleEnded = false;

    void Update()
    {
        // Se la battaglia è finita, non fa nulla
        if (battleEnded) return;

        // Se uno dei due è morto, stoppa tutto
        if (!a.IsAlive() || !b.IsAlive())
        {
            battleEnded = true;
            Debug.Log("Uno dei due eroi è stato eliminato. Duello terminato.");
            return;
        }

        // Calcola la velocità totale (base + arma)
        int speedA = a.BaseStats.spd + a.Weapon.BonusStats.spd;
        int speedB = b.BaseStats.spd + b.Weapon.BonusStats.spd;

        // Determina chi attacca per primo
        if (speedA >= speedB)
        {
            AttackRound(a, b); // A attacca B
            if (b.IsAlive()) AttackRound(b, a); // Se B sopravvive, risponde
        }
        else
        {
            AttackRound(b, a); // B attacca A
            if (a.IsAlive()) AttackRound(a, b); // Se A sopravvive, risponde
        }
    }

    void AttackRound(Hero attacker, Hero defender)
    {
        // Se uno dei due non è vivo, non attacca
        if (!attacker.IsAlive() || !defender.IsAlive()) return;

        Debug.Log($"{attacker.Name} attacca {defender.Name}!");

        // Controlla se il colpo va a segno
        if (!GameFormulas.HasHit(attacker.BaseStats, defender.BaseStats))
        {
            Debug.Log($"{attacker.Name} ha mancato il bersaglio!");
            return;
        }

        // Controlla vantaggio/svantaggio elementale
        if (GameFormulas.HasElementAdvantage(attacker.Weapon.Elem, defender))
        {
            Debug.Log("WEAKNESS!");
        }
        else if (GameFormulas.HasElementDisadvantage(attacker.Weapon.Elem, defender))
        {
            Debug.Log("RESIST!");
        }

        // Calcola il danno effettivo
        int damage = GameFormulas.CalculateDamage(attacker, defender);
        Debug.Log($"{attacker.Name} infligge {damage} danni a {defender.Name}.");

        // Applica il danno
        defender.TakeDamage(damage);

        // Se il difensore è morto, stampa il vincitore
        if (!defender.IsAlive())
        {
            Debug.Log($"{defender.Name} è stato sconfitto!");
            Debug.Log($"{attacker.Name} vince il duello!");
            battleEnded = true;
        }
    }
}
