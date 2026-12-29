# TecniQ per Windows

Assistente tecnico gratuito in italiano per edilizia, impianti e sicurezza. Versione 0.2.2 Alpha.

## Installazione

1. Apri [la versione 0.2.2](https://github.com/SirColtri95/TecniQ/releases/tag/v0.2.2) e scarica **TecniQ-Setup.exe**. Il programma non ha firma digitale. Il file SHA256.txt serve per controllare l’integrità.
2. Avvia il programma di installazione su Windows 10 o 11 x64 con .NET Framework 4.8. Non occorre installare Ollama.
3. Al primo avvio controlla le dimensioni mostrate e conferma il download da Hugging Face. Se la connessione si interrompe, premi **Configura Qwen** per riprendere. Se rifiuti, puoi consultare le schede.
4. Attendi lo stato “pronto”. Scrivi una domanda, poi una precisazione. Usa **Leggi sintesi interna** e **Consulta documento gratuito** per approfondire.

## Consultazione delle fonti

Le voci [€] aprono il catalogo solo dopo conferma. Le sintesi originali sono disponibili offline. La ricerca online invia le parole confermate a Google tramite il browser, con filtro per sito. I risultati non entrano nella chat. Per TECO gas la risposta guidata distingue la R2 dai modelli non documentati. Per impostazione predefinita la risposta appare completa. Attiva Mostra mentre scrive prima di inviare per visualizzare il testo a blocchi. In assenza di schede pertinenti la chat non interroga il modello. Chiudi la vecchia versione e installa sopra la precedente per conservare i modelli.

## Come viene scelto Qwen3

La scelta iniziale è prudenziale. Con meno di 12 GB di RAM viene proposto 0,6B, da 12 GB 1,7B, da 16 GB con almeno 6000 MB video oppure 32 GB di RAM 4B, da 16 GB con almeno 12000 MB video 8B. La memoria video riportata da Windows può essere sottostimata. Puoi cambiare modello e premere Configura Qwen. La velocità dipende dal PC. In caso di problemi con Vulkan il programma riprova sulla CPU.

Il motore llama.cpp è incluso. Le quantizzazioni GGUF Q4_K_M di Qwen3 sono distribuite da [Unsloth](https://huggingface.co/unsloth) e scaricate separatamente. Le revisioni e i valori SHA-256 sono in modelli.txt. La verifica avviene a download completato.

## Limiti e riservatezza

La chat usa una porzione della conversazione e fino a tre schede selezionate per parole chiave. Non legge automaticamente le pagine collegate. Le 23 schede non contengono i testi integrali UNI o CEI. Le fonti proposte possono non essere pertinenti. L’IA può sbagliare e non certifica la conformità. Rivolgiti a un professionista abilitato per le verifiche di sicurezza.

Chat e modelli sono locali in %LOCALAPPDATA%\TecniQ. La cronologia della conversazione è in chiaro. Evita dati sensibili. Cancella conversazione elimina il file. La disinstallazione rimuove anche i modelli scaricati e la cronologia.

## Sviluppo

Su Windows x64, compila.cmd costruisce il programma ed esegue test di ricerca e selezione. Il flusso GitHub Actions usa PowerShell 7 e Inno Setup 6, scarica i motori ufficiali, prepara il catalogo, installa il programma e prova una generazione reale prima di disinstallare. Il test automatico verifica che il modello risponda, senza validare il contenuto tecnico.