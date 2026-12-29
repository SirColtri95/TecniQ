# TecniQ per Windows

Assistente tecnico gratuito in italiano per edilizia, impianti e sicurezza. Versione 0.4.5 Alpha.

## Installazione

1. Apri [la versione 0.4.5](https://github.com/SirColtri95/TecniQ/releases/tag/v0.4.5) e scarica **TecniQ-Setup.exe**. Il programma non ha firma digitale. Il file SHA256.txt serve per controllare l’integrità.
2. Avvia il programma di installazione su Windows 10 o 11 x64 con .NET Framework 4.8. Non occorre installare Ollama.
3. Al primo avvio controlla le dimensioni mostrate e conferma il download da Hugging Face. Se la connessione si interrompe, premi **Configura Qwen** per riprendere. Se rifiuti, puoi consultare le schede.
4. Attendi lo stato “pronto”. Scrivi una domanda, poi una precisazione. Usa **Leggi sintesi interna** e **Consulta documento gratuito** per approfondire.

## CEI 64-8 • Storico 2007

Scegli CEI 2007 oppure digita «CEI 64-8:2007 bagno». Il filtro ordina i rimandi tematici in base alle parole della domanda. La numerazione riguarda il PDF di 708 pagine della sesta edizione, ISBN 978-88-432-0047-4. Apri riferimento rimanda al PDF esterno con la pagina selezionata. Il browser potrebbe ignorare il numero di pagina. Collega PDF locale memorizza solo il percorso della tua copia in %LOCALAPPDATA%\TecniQ\Cei2007.txt. Il lettore predefinito apre il file e mostra la pagina iniziale, usa il numero indicato nell’indice. Scollega PDF non elimina il documento. Il volume non è incluso nell’installer né viene fornito all’IA. Per l’edizione successiva consulta il comunicato CEI del 2024.

## UNI 7129 • Storico

Premi Gas 1993 nella barra laterale oppure scrivi «UNI 7129:1992 ventilazione». La prima apertura richiede Internet. Lascia aperta la finestra fino alla conferma della disponibilità offline. Il programma scarica direttamente dalla Gazzetta Ufficiale le due parti dell’allegato 1 al DM 21 aprile 1993 e i due supplementi grafici. La ricerca locale riguarda le due parti HTML del 1993. Usa Invio per l’occorrenza successiva. Le righe a video sono locali, per citare controlla il paragrafo e la pagina stampata. Controlla sempre nel PDF le figure, le formule e le tabelle.

- [Supplemento ordinario 43 del 1993](https://www.gazzettaufficiale.it/eli/gu/1993/05/03/101/so/43/sg/pdf) — edizione 1992.
- [Supplemento ordinario 97 del 2006](https://www.gazzettaufficiale.it/eli/gu/2006/04/15/89/so/97/sg/pdf) — contiene l’edizione 2001, consultabile nel lettore PDF.

Le copie sono in %LOCALAPPDATA%\TecniQ\Storico7129 e sono rimosse dalla disinstallazione. Aggiorna ripete il download senza eliminare le copie precedenti se una richiesta fallisce. Il software non distribuisce nel repository i testi UNI. Non usa le edizioni storiche come fonte di istruzioni per nuove installazioni. Non sono incluse le modifiche intermedie come testo coordinato.

## Modulo gas

Prova «Posso mettere un raccordo multistrato gas sotto traccia?» e specifica poi «Giacomini Multigas a pressare» oppure «APE Multygas, attraversamento perimetrale». Il riconoscimento usa parole chiave e tiene il contesto della posa per i chiarimenti brevi. Cancella la conversazione per azzerare il contesto. I documenti dei produttori descrivono solo i rispettivi sistemi e non sostituiscono le norme tecniche. Per domande sulla somma delle portate a gas viene proposto il DM 8 novembre 2019, art. 1. In caso di possibile fuga di gas viene mostrato un avviso locale senza attendere Internet o Qwen. Il rilevamento testuale non è un dispositivo di sicurezza.

## Fonti e citazioni

L’archivio contiene sintesi originali con collegamenti gratuiti, articoli italiani da [Normattiva Open Data](https://dati.normattiva.it/) e atti europei da [EUR-Lex](https://eur-lex.europa.eu/). Apri Archivio per filtrare per settore e cercare per riferimento, titolo o anteprima. Le voci [Testo] sono consultabili offline. Le voci [Sintesi] non includono il documento esterno.

I dati Normattiva sono attribuiti a Normattiva, licenza [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Il programma indicizza una selezione di articoli delle raccolte AKN e normalizza spazi e marcatori. Le copie XML sono nella cartella Biblioteca. Per EUR-Lex, © Unione europea, sono stati estratti testi italiani delle versioni pubblicate, non consolidate. Tabelle e allegati possono perdere formattazione. Verificare sempre sul portale ufficiale modifiche, vigenza ed eccezioni.

Per una domanda come «Chi rilascia la dichiarazione di conformità?» il programma seleziona il riferimento e riporta una frase dalla copia archiviata. L’individuazione del comma è automatica e può sbagliare. La spiegazione di Qwen non ha valore certificativo. Per la posa esposta alle intemperie della K164 la scheda del produttore non consente da sola un verdetto.

## Web e dati locali

La ricerca è automatica. A ogni invio TecniQ trasmette a Normattiva parole presenti nel vocabolario tecnico dell’archivio e cerca articoli per identificativo. Consulta anche pagine HTML pubbliche correlate. Non serve una chiave. Non inserire dati personali. Se mancano termini riconosciuti l’indice cerca «impianti edifici». Il pulsante di ricerca manuale usa Google separatamente nel browser.

Il confronto ignora spazi, maiuscole e punteggiatura. Una corrispondenza testuale non prova applicabilità al caso. I riscontri sono in %LOCALAPPDATA%\TecniQ\Riscontri. Trovi testi di articoli recuperati da Normattiva, metadati dei risultati e impronte degli estratti esterni. Le nuove versioni vengono conservate separatamente. La cronologia è in chiaro e si cancella dall’app. Disinstallando si rimuovono anche modelli e riscontri. Per aggiornare installa sopra la versione precedente.

## Compilazione

Genera Biblioteca con biblioteca.py (Python 3, requests e beautifulsoup4) oppure estrai Biblioteca.zip dalla release nella cartella del progetto. Avvia compila.cmd su Windows x64. La pubblicazione richiede la raccolta generata dal flusso fonti.yml oppure la copia allegata alla versione 0.4.1.

## Climatizzazione ed elettrico

9 schede clima con risposte mirate su libretto, controllo estivo, certificati e altri temi. 31 rimandi alle pagine UNAE sulla CEI 64-8, materiale formativo. La pagina UNI 10339 documenta il ritiro. Le sintesi sono locali e non costituiscono verifiche di conformità.
