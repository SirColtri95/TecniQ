# TecniQ per Windows

Assistente tecnico gratuito in italiano per edilizia, impianti e sicurezza. Versione 0.4.7 Alpha.

## Installazione

1. Apri [la versione 0.4.7](https://github.com/SirColtri95/TecniQ/releases/tag/v0.4.7) e scarica **TecniQ-Setup.exe**. Il programma non ha firma digitale. Il file SHA256.txt serve per controllare l’integrità.
2. Avvia il programma di installazione su Windows 10 o 11 x64 con .NET Framework 4.8. Non occorre installare Ollama.
3. Al primo avvio controlla le dimensioni mostrate e conferma il download da Hugging Face. Se la connessione si interrompe, apri **Modello** e scegli **Configura Qwen**.
4. Scrivi la domanda e premi Invio. Per un prodotto specifica modello e condizioni di posa.

## Chat

La finestra mostra la conversazione e una riga di scrittura. Le raccolte tecniche restano interne. Per eliminare la cronologia dal PC scegli **Cancella conversazione** e conferma. Una risposta in corso viene scartata. Attendi che il pulsante Invia torni disponibile. I modelli e i riscontri tecnici restano sul PC.

Le indicazioni sono orientative. I riferimenti storici del gas e dell’elettrico non attestano la conformità di nuovi impianti. L’app può rispondere da contenuti locali anche se la verifica online non riesce. La raccolta non è stata validata integralmente da un professionista.

## Web e dati locali

La ricerca è automatica. A ogni invio TecniQ trasmette a Normattiva parole presenti nel vocabolario tecnico dell’archivio e cerca articoli per identificativo. Consulta anche pagine HTML pubbliche correlate. Non serve una chiave. Non inserire dati personali. Se mancano termini riconosciuti l’indice cerca «impianti edifici».

Il confronto ignora spazi, maiuscole e punteggiatura. Una corrispondenza testuale non prova applicabilità al caso. I riscontri sono in %LOCALAPPDATA%\TecniQ\Riscontri. Trovi testi di articoli recuperati da Normattiva, metadati dei risultati e impronte degli estratti esterni. Le nuove versioni vengono conservate separatamente. La cronologia è in chiaro e si cancella dall’app. Disinstallando si rimuovono anche modelli e riscontri. Per aggiornare installa sopra la versione precedente.

## Compilazione

Genera Biblioteca con biblioteca.py (Python 3, requests e beautifulsoup4) oppure estrai Biblioteca.zip dalla release nella cartella del progetto. Avvia compila.cmd su Windows x64. La pubblicazione richiede la raccolta generata dal flusso fonti.yml oppure la copia allegata alla versione 0.4.1.

## Climatizzazione ed elettrico

9 schede clima con risposte mirate su libretto, controllo estivo, certificati e altri temi. 31 rimandi alle pagine UNAE sulla CEI 64-8, materiale formativo. La pagina UNI 10339 documenta il ritiro. Le sintesi sono locali e non costituiscono verifiche di conformità.
