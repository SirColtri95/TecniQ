# TecniQ per Windows

Assistente tecnico intelligente per le normative italiane di edilizia, impiantistica e sicurezza sul lavoro.

Versione gratuita 0.1.0 Alpha in italiano. Apri TecniQ.exe dopo aver estratto lo ZIP. Per Windows a 64 bit con .NET Framework 4.8. Eseguibile senza firma digitale.

Scrivi ad esempio «Chi rilascia la dichiarazione di conformità?» oppure «Presa in bagno». Seleziona un settore per filtrare. Cancella la domanda e premi Cerca per tornare all’elenco.

Le 13 schede originali sono un indice orientativo. La ricerca locale per parole chiave può proporre risultati non pertinenti. Nessuna IA, nessuna verifica automatica degli aggiornamenti o della conformità. I collegamenti richiedono Internet. Le norme UNI e CEI integrali non sono incluse. Prima di intervenire consulta le fonti vigenti, le istruzioni del produttore e un tecnico abilitato.

## Compilazione
Esegui compila.cmd su Windows x64. Il comando incorpora fonti.txt, compila il programma ed esegue i test. Il codice di uscita 0 indica esito positivo.

## Pubblicazione
Carica i sorgenti, compreso .github/workflows/release.yml, sul ramo principale. Da GitHub Actions seleziona Pubblica TecniQ e avvia manualmente il flusso sul ramo principale. La prima esecuzione crea la versione preliminare v0.1.0. Nessuna licenza di riutilizzo del codice è stata scelta.
