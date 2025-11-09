# **Progetto di Fine Modulo M2 – Epicode Master**

*(Strutture dati, Classi, Struct, Enum, Incapsulamento e Logica di Combattimento in Unity C#)*

---

## **Project Description**

Questo repository contiene il **Progetto di fine Modulo 2** del *Master in Game Development (Epicode)*, sviluppato in **Unity 2022.3+**.
L’obiettivo del progetto è creare un **sistema di combattimento RPG testuale** basato su **classi, struct, enum e funzioni statiche**, simulando un duello tra due eroi con caratteristiche, armi, resistenze e debolezze elementali.

Il progetto integra concetti fondamentali di **OOP (Object-Oriented Programming)** in C#, tra cui:

* Costruttori, metodi statici e proprietà (get/set)
* Serializzazione e visibilità in Inspector
* Gestione della memoria tramite reference e copy-by-value
* Logica modulare con funzioni riutilizzabili e test incrementale in Console

Ogni script è stato strutturato per evidenziare una parte del sistema:

* `Stats` → gestione dei valori base (atk, def, spd, ecc.)
* `ELEMENT` → gestione degli elementi e delle affinità
* `Weapon` → logica di arma, tipo di danno e bonus
* `Hero` → incapsulamento e comportamento del personaggio
* `GameFormulas` → calcoli statici di danno, vantaggi e probabilità
* `M1ProjectTest` → simulazione di duello tra due Hero con log dinamico in Console

---

## **Learning Objectives & Demonstrated Skills**

### **Programmazione a Oggetti e Strutture Dati**

* Creazione e utilizzo di `struct` serializzabili (`Stats`)
* Dichiarazione e incapsulamento di classi (`Hero`, `Weapon`)
* Comprensione della differenza tra value type e reference type
* Utilizzo di costruttori personalizzati per inizializzare oggetti complessi

### **Enum e Tipizzazione Sicura**

* Creazione di enumeratori (`ELEMENT`, `DAMAGE_TYPE`)
* Gestione dei tipi enumerativi come menu a tendina in Inspector
* Uso degli enum per evitare errori logici e semplificare la lettura del codice

### **Incapsulamento e Accesso ai Dati**

* Dichiarazione di campi `private` con `[SerializeField]`
* Proprietà pubbliche con `get` e `set`
* Limitazione delle modifiche dirette mantenendo la serializzazione per Unity

### **Logica e Calcolo di Gioco**

* Implementazione di funzioni statiche per la logica di battaglia (`GameFormulas`)
* Calcolo di probabilità (`HasHit`, `IsCrit`) con `Random.Range()`
* Gestione dei vantaggi e svantaggi elementali (`EvaluateElementalModifier`)
* Calcolo del danno finale (`CalculateDamage`) con modificatori, critici e limiti min/max

### **Problem Solving e Debug**

* Debugging progressivo con `Debug.Log()` e `Debug.LogWarning()`
* Identificazione di casi limite (danno negativo, HP sotto zero, miss consecutivi)
* Verifica di corretto ordine di esecuzione (velocità, turni, condizioni di vittoria)

---

## **System Breakdown**

| Componente        | Descrizione                                                                                                                   |
| ----------------- | ----------------------------------------------------------------------------------------------------------------------------- |
| **Stats**         | Struct serializzabile con variabili base (atk, def, res, spd, crt, aim, eva). Include costruttore e funzione statica `Sum()`. |
| **ELEMENT**       | Enum di tipo chiuso (NONE, FIRE, ICE, LIGHTNING). Usato per vantaggi e svantaggi nei calcoli.                                 |
| **Weapon**        | Classe serializzabile che contiene nome, tipo di danno (`DAMAGE_TYPE`), elemento e bonus `Stats`.                             |
| **Hero**          | Classe principale per personaggi, con HP, resistenze, armi e funzioni (`AddHp`, `TakeDamage`, `IsAlive`).                     |
| **GameFormulas**  | Classe statica con tutte le funzioni di calcolo: vantaggi, colpi, critici e danni totali.                                     |
| **M1ProjectTest** | Script principale per il duello tra due eroi, con output testuale completo e condizioni di vittoria.                          |

---

## **Gameplay Logic**

1. Ogni `Hero` ha statistiche di base e bonus dati da un’arma.
2. Il turno d’attacco è deciso dalla somma delle velocità (`spd`) di base + arma.
3. L’attaccante tenta di colpire il difensore (probabilità basata su `aim` - `eva`).
4. Se colpisce, il sistema verifica vantaggio/svantaggio elementale:

   * **Weakness** → danno × 1.5
   * **Resist** → danno × 0.5
5. Il danno viene calcolato e, se critico, moltiplicato × 2.
6. Il difensore subisce i danni, e se gli HP ≤ 0 viene dichiarato il vincitore.

---

## **Esempio di Output (Console Log)**

```
──────────────────────────────
Michele attacca Michele2!
CRIT
Michele infligge 18 danni a Michele2.
Michele2 è stato sconfitto!
Michele vince il duello!
──────────────────────────────
```

---

## **Technical Requirements**

* Unity **2022.3 LTS** o superiore
* Scripting Runtime: **.NET Standard 2.1**
* Linguaggio: **C#**
* Nessun pacchetto esterno richiesto

---

## **How to Open (Unity 2022.3+)**

1. Clona o scarica il repository.
2. Apri **Unity Hub** e crea un progetto 3D con la stessa versione.
3. Copia le cartelle `Assets/`, `Packages/`, `ProjectSettings/`.
4. Apri la scena di test (es. `M1ProjectScene.unity`).
5. Aggiungi lo script `M1ProjectTest` a un GameObject vuoto.
6. Assegna i due eroi (`Hero A` e `Hero B`) dall’Inspector.
7. Premi **Play** e osserva i risultati in Console.

---

## **Usage**

* Modifica le `Stats` direttamente dall’Inspector per testare vari scenari.
* Cambia gli `ELEMENT` per verificare i vantaggi e svantaggi elementali.
* Osserva come cambiano i risultati dei colpi e dei critici.
* Aggiungi debug personalizzati per analizzare il flusso della logica.

---

## **Troubleshooting**

| Errore                    | Possibile causa                   | Soluzione                                  |
| ------------------------- | --------------------------------- | ------------------------------------------ |
| **0 danni inflitti**      | atk ≤ def o mod. elementale = 0.5 | Aumenta atk o riduci def/res               |
| **MISS costante**         | aim troppo basso rispetto a eva   | Alza aim o aggiungi bonus all’arma         |
| **Nessun log in Console** | Oggetto non assegnato             | Assegna Hero A e Hero B in Inspector       |
| **Duello infinito**       | `battleEnded` non settato         | Verifica condizione `IsAlive()` nel codice |

---

## **Learning Highlights**

| Concetto          | Descrizione                                                 |
| ----------------- | ----------------------------------------------------------- |
| Struct & Class    | Comprensione di value/reference type e costruttori          |
| Enum              | Creazione di menu a tendina e gestione logica di tipo       |
| Incapsulamento    | Campi privati con proprietà pubbliche                       |
| Funzioni statiche | Calcoli riutilizzabili senza istanze                        |
| Serializzazione   | Esposizione in Inspector con `[System.Serializable]`        |
| Debugging         | Verifica dello stato del duello tramite `Debug.Log()`       |
| Logica di Gioco   | Simulazione di un duello a turni con condizioni e vincitore |

---

## **Project Preview (HTML Embed)**

<div align="center">
  <img src="Screen.PNG" width="1000" alt="Anteprima del duello in Console"/>
  <p><i>Simulazione di combattimento tra due eroi in Console Unity.</i></p>
</div>

---

## **Summary**

Questo progetto rappresenta la sintesi del Modulo 2 del Master Epicode, consolidando:

* L’uso di classi, struct ed enum per costruire sistemi modulari in Unity.
* La capacità di incapsulare dati e calcolare logiche complesse.
* La creazione di una simulazione completa di gameplay puramente logico.

**Obiettivo finale:**
sviluppare solide basi per la costruzione di *combat systems*, *AI di gioco* e *sistemi di statistiche* in Unity — elementi fondamentali per lo sviluppo di giochi RPG e di gameplay sistemico.

---


