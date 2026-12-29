using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Management;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Diagnostics;

partial class TecniQ : Form {
 static string[][] dati;
 static bool Pagamento(string[] r){return r[2].StartsWith("UNI ")||r[2].StartsWith("CEI ");}
 static bool Teco(string q){return Regex.IsMatch(q,@"(?i)\bteco\b")&&Regex.IsMatch(q,@"(?i)\b(gas|valvol\w*|intercett\w*|r2)\b");}
 static bool R2(string q){return Regex.IsMatch(q,@"(?i)\br2\b");}
 static int Punti(string[] r,string q){
  return Regex.Split(q.ToLowerInvariant(),@"\W+").Distinct().Count(w=>r[3].Split(' ').Any(k=>(k=="pos"?w==k:w.StartsWith(k))) || (w.Length>=3 && !(" per con una del della alla che ").Contains(" "+w+" ") && (r[0]+" "+r[2]).ToLowerInvariant().Contains(w)));
 }
 static string[][] Cerca(string q,int settore,string nome){
  if(Teco(q))return R2(q)?dati.Where(r=>r[2]=="TECO • R2").ToArray():new string[0][];
  return dati.Where(r=>settore==0 || r[0]==nome).Where(r=>q.Trim()=="" || Punti(r,q)>0).OrderByDescending(r=>Punti(r,q)).ToArray();
 }
 [STAThread] static int Main(string[] args){
  using(var s=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("fonti.txt")))
   dati=s.ReadToEnd().Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries).Select(l=>l.Trim().Split('|')).ToArray();
  if(args.Contains("--test")){
   if(!Verdetto("K164")||!Verdetto("Ma quindi è fuori norma?")||Verdetto("Come funziona una pompa di calore?"))return 7;
   if(dati.Length!=23||dati.Count(Pagamento)!=6||Cerca("valvola TECO gas esterno",0,"").Length!=0||Cerca("TECO R2",0,"").Single()[2]!="TECO • R2")return 6;
   if(dati.Any(r=>r.Length!=6||new Uri(r[5]).Scheme!="https")||dati.Select(r=>r[0]).Distinct().Count()!=9)return 1;
   foreach(var t in new[]{"scarico wc|Scarichi","presa in bagno|Bagni","chi rilascia la dichiarazione|Chi","terminale vicino alla finestra|Terminali"})
    if(!Cerca(t.Split('|')[0],0,"").First()[1].StartsWith(t.Split('|')[1]))return 2;
   if(Indice(8,0)!=0||Indice(16,0)!=1||Indice(16,8192)!=2||Indice(16,16000)!=3)return 3;
   return Cerca("astronomia",0,"").Length;
  }
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  if(args.Contains("--prova"))return Prova();
  bool unico;
  using(var mutex=new Mutex(true,@"Local\TecniQ-020",out unico)){
   if(!unico){MessageBox.Show("TecniQ è già aperto.");return 0;}
   Application.EnableVisualStyles();Application.Run(new TecniQ());return 0;
  }
 }
 Color sfondo=Color.FromArgb(15,24,39),pannello=Color.FromArgb(29,44,63),menta=Color.FromArgb(93,222,193);
 T A<T>(T c,int x,int y,int w,int h,string t) where T:Control{
  c.SetBounds(x,y,w,h);c.Text=t;c.BackColor=pannello;c.ForeColor=Color.White;Controls.Add(c);
  if(c is Button){var b=c as Button;b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.Cursor=Cursors.Hand;}
  return c;
 }
 RichTextBox chat;TextBox q;ComboBox modello;Label stato;Button invia,avvia;ProgressBar barra;ListBox elenco;
 Button doc;bool attesaTeco;
 void Apri(string link){try{Process.Start(link);}catch{MessageBox.Show("Browser non disponibile.");}}
 void Web(){
  using(var f=new Form{Text="Cerca online • verifica i risultati sul sito originale",ClientSize=new Size(540,178),StartPosition=FormStartPosition.CenterParent}){
   var siti=new ComboBox{Left=15,Top=15,Width=510,DropDownStyle=ComboBoxStyle.DropDownList};
   foreach(var host in dati.Where(r=>!Pagamento(r)).Select(r=>new Uri(r[5]).Host).Distinct())siti.Items.Add(host);
   siti.SelectedIndex=0;
   var parole=new TextBox{Left=15,Top=51,Width=510,MaxLength=250,Text=q.Text};
   var nota=new Label{Left=15,Top=82,Width=510,Height=42,Text="Il browser invierà queste parole a Google per cercare solo nel sito scelto. Evita dati personali. Qwen non legge i risultati."};
   var ok=new Button{Left=325,Top=130,Width=200,Height=34,Text="Cerca nel browser",DialogResult=DialogResult.OK};
   f.Controls.AddRange(new Control[]{siti,parole,nota,ok});f.AcceptButton=ok;
   if(f.ShowDialog(this)==DialogResult.OK&&parole.Text.Trim()!="")Apri("https://www.google.com/search?q="+Uri.EscapeDataString("site:"+siti.Text+" "+parole.Text.Trim()));
  }
 }
 string[][] schede;bool pronto,occupato;CancellationTokenSource token=new CancellationTokenSource();
 string storico=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"TecniQ","cronologia.txt");
 CheckBox progressiva;
 [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]
 static extern IntPtr SendMessage(IntPtr hwnd,int msg,IntPtr wp,IntPtr lp);
 static bool Verdetto(string testo){
  return Regex.IsMatch(testo,@"(?i)\b(k[\s-]*164|fuori\s+norma|a\s+norma|conform\w*|vietat\w*|ammess\w*|regolar[ei])\b");
 }
 void Scrivi(StringBuilder buffer){
  if(IsDisposed||chat.IsDisposed||!chat.Visible)return;
  string blocco;
  lock(buffer){if(buffer.Length==0)return;blocco=buffer.ToString();buffer.Clear();}
  var h=chat.Handle;
  SendMessage(h,11,IntPtr.Zero,IntPtr.Zero);
  try{
   chat.Select(chat.TextLength,0);chat.SelectionColor=Color.White;
   chat.SelectedText=blocco;chat.ScrollToCaret();
  }finally{SendMessage(h,11,new IntPtr(1),IntPtr.Zero);chat.Invalidate();}
 }
 void Riga(string chi,string testo){
  chat.SelectionStart=chat.TextLength;chat.SelectionColor=menta;chat.AppendText(chi+"\n");
  chat.SelectionColor=Color.White;chat.AppendText(testo+"\n\n");chat.ScrollToCaret();
 }
 void Lista(string testo){
  schede=Cerca(testo,0,"");elenco.Items.Clear();
  doc.Enabled=false;doc.Text="Nessun documento";foreach(var r in schede)elenco.Items.Add((Pagamento(r)?"[€] ":"")+r[2]);
  if(schede.Length>0)elenco.SelectedIndex=0;
 }
 void Blocco(bool b){occupato=b;progressiva.Enabled=!b;modello.Enabled=avvia.Enabled=invia.Enabled=!b;}
 async void Configura(object sender,EventArgs e){
  if(occupato||modello.SelectedIndex<0)return;
  int i=modello.SelectedIndex;
  Blocco(true);pronto=false;Stop();barra.Value=0;
  try{
   var ct=token.Token;
   stato.Text="Preparazione di Qwen…";
   await Task.Run(()=>Scarica(i,(p,t)=>BeginInvoke(new Action(()=>{barra.Value=p;stato.Text=t;})),ct));
   stato.Text="Caricamento del modello…";
   bool accel=gpu>=4096;
   await Task.Run(()=>{if(accel)try{Avvia(i,true,ct);return;}catch(Exception){ct.ThrowIfCancellationRequested();accel=false;}Avvia(i,false,ct);});
   pronto=true;barra.Value=100;stato.Text="Qwen3 "+catalogo[i][0]+"B pronto   •   "+(accel?"Vulkan":"CPU")+"   •   Elaborazione locale";
   File.WriteAllText(Path.Combine(dir,"scelta.txt"),i.ToString());
  }catch(Exception ex){stato.Text="IA non disponibile";if(!IsDisposed)Riga("CONFIGURAZIONE",ex.Message+" Premi Configura per riprovare.");}
  finally{Blocco(false);}
 }
 async void Chiedi(object sender,EventArgs e){
  string domanda=q.Text.Trim();if(occupato||domanda=="")return;
  if(attesaTeco&&R2(domanda))domanda="TECO gas "+domanda;
  attesaTeco=Teco(domanda)&&!R2(domanda);
  Lista(domanda);string passato=chat.Text;if(passato.Length>1300)passato=passato.Substring(passato.Length-1300);
  Riga("TU",domanda);q.Clear();
  if(Verdetto(domanda)&&!Regex.IsMatch(domanda,@"(?i)dichiarazione (di )?conformit") ){
   Riga("VERIFICA NECESSARIA","Non posso stabilire se l’installazione sia a norma. L’assenza di una fonte non dimostra un divieto. Servono la documentazione della variante esatta e le condizioni di posa. Fai verificare il caso da un tecnico abilitato.");
   File.WriteAllText(storico,chat.Text);return;
  }
  if(Teco(domanda)){
   Riga("TECNIQ   /   VERIFICA MODELLO",attesaTeco?"Qual è il codice esatto della valvola TECO? Cerca la sigla sul corpo o sulla confezione. Per valutare la posa esterna serve anche sapere se la pioggia la colpisce direttamente. Ho una scheda specifica solo per R2.":schede[0][4]+" Apri il documento TECO nella colonna sinistra.");
   File.WriteAllText(storico,chat.Text);return;
  }
  var refs=schede.Where(r=>!Pagamento(r)).Take(3).ToArray();
  if(refs.Length==0&&schede.Length>0){Riga("SINTESI INTERNA   /   TESTO INTEGRALE NON DISPONIBILE",schede[0][4]);return;}
  if(refs.Length==0){Riga("NESSUNA FONTE PERTINENTE","Non ho una scheda per questa domanda. Indica marca, modello e tipo di impianto oppure usa Cerca online per sito.");File.WriteAllText(storico,chat.Text);return;}
  string contesto=String.Join("\n",refs.Select(r=>r[2]+" — "+r[4]));
  if(!pronto){Riga("SOLO SCHEDE",refs.Length>0?contesto:"Nessuna scheda pertinente. Configura Qwen per la chat.");return;}
  Blocco(true);string prima=stato.Text;stato.Text="Qwen sta preparando la risposta…";
  try{
   Riga("TECNIQ   /   IA","");var timer=Stopwatch.StartNew();
   var buffer=new StringBuilder();
   using(var tick=new System.Windows.Forms.Timer{Interval=160}){
    tick.Tick+=delegate{Scrivi(buffer);};
    if(progressiva.Checked)tick.Start();
    try{await Task.Run(()=>Risposta(domanda,contesto,passato,360,piece=>{lock(buffer){buffer.Append(piece);}}));}
    finally{tick.Stop();}
    if(IsDisposed)return;
    Scrivi(buffer);
   }
   chat.AppendText("\n\n");prima=prima.Split('|')[0].Trim()+" | "+timer.Elapsed.TotalSeconds.ToString("0.0")+" s";
   Riga("SCHEDE PROPOSTE  •  DA VERIFICARE",refs.Length==0?"Nessun riscontro locale":String.Join("  ·  ",refs.Select(r=>r[2])));
   File.WriteAllText(storico,chat.Text);
  }catch(Exception ex){Riga("ERRORE",ex.Message+" Puoi riavviare il modello con Configura.");}
  finally{stato.Text=prima;Blocco(false);q.Focus();}
 }
 TecniQ(){
  DoubleBuffered=true;
  Text="TecniQ   /   0.2.2 Alpha";Font=new Font("Segoe UI",10);BackColor=sfondo;
  ClientSize=new Size(1020,660);MinimumSize=Size;StartPosition=FormStartPosition.CenterScreen;
  var logo=A(new Label(),22,12,230,50,"TecniQ");logo.Font=new Font(Font.FontFamily,23,FontStyle.Bold);logo.ForeColor=menta;logo.BackColor=sfondo;
  stato=A(new Label(),280,23,500,25,"Rilevamento hardware…");stato.BackColor=sfondo;stato.ForeColor=menta;
  progressiva=A(new CheckBox(),795,18,200,30,"Mostra mentre scrive");progressiva.BackColor=sfondo;
  barra=A(new ProgressBar(),280,51,715,5,"");
  modello=A(new ComboBox(),22,80,235,32,"");modello.DropDownStyle=ComboBoxStyle.DropDownList;
  avvia=A(new Button(),22,119,235,36,"Configura Qwen");avvia.Click+=Configura;
  var pc=A(new Label(),22,168,235,95,"");pc.BackColor=sfondo;
  A(new Button(),22,270,235,34,"Tutte le schede").Click+=delegate{Lista("");};
  elenco=A(new ListBox(),22,315,235,117,"");elenco.HorizontalScrollbar=true;elenco.BorderStyle=BorderStyle.None;
  A(new Button(),22,438,235,34,"Leggi sintesi interna").Click+=delegate{if(elenco.SelectedIndex>=0){var r=schede[elenco.SelectedIndex];MessageBox.Show(r[4]+"\n\n"+(Pagamento(r)?"Testo integrale a pagamento, non incluso.":"Consulta il documento originale per approfondire."),r[1]);}};
  doc=A(new Button(),22,480,235,34,"Consulta documento");
  elenco.SelectedIndexChanged+=delegate{int i=elenco.SelectedIndex;if(i<0)return;doc.Enabled=true;doc.Text=Pagamento(schede[i])?"Catalogo a pagamento (€)":"Consulta documento gratuito";};
  doc.Click+=delegate{int i=elenco.SelectedIndex;if(i<0)return;var r=schede[i];if(!Pagamento(r)||MessageBox.Show("Il testo integrale è a pagamento. Aprire il catalogo esterno?",r[2],MessageBoxButtons.YesNo)==DialogResult.Yes)Apri(r[5]);};
  A(new Button(),22,524,235,34,"Cerca online per sito").Click+=delegate{Web();};
  A(new Button(),22,584,235,42,"Cancella conversazione").Click+=delegate{if(!occupato&&MessageBox.Show("Eliminare anche la copia locale?","Cronologia",MessageBoxButtons.YesNo)==DialogResult.Yes){attesaTeco=false;File.Delete(storico);chat.Clear();Lista("");}};
  chat=A(new RichTextBox(),280,80,715,484,"");chat.ReadOnly=true;chat.BorderStyle=BorderStyle.None;chat.DetectUrls=false;chat.Font=new Font(Font.FontFamily,11);chat.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;
  q=A(new TextBox(),280,588,588,40,"");q.Font=new Font(Font.FontFamily,13);q.MaxLength=1000;q.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Bottom;
  invia=A(new Button(),881,580,114,42,"Invia");invia.Anchor=AnchorStyles.Bottom|AnchorStyles.Right;invia.BackColor=menta;invia.ForeColor=sfondo;invia.Click+=Chiedi;AcceptButton=invia;
  var nota=A(new Label(),280,631,730,24,"L’IA può sbagliare. Verifica le fonti. La conversazione viene salvata su questo PC.");nota.Anchor=AnchorStyles.Bottom|AnchorStyles.Left;nota.BackColor=sfondo;
  Lista("");Blocco(true);
  Shown+=async delegate{
   try{
    Leggi();if(File.Exists(storico))chat.Text=File.ReadAllText(storico);else Riga("BENVENUTO","Scrivi una domanda tecnica. Per un prodotto indica marca e modello. Le schede a sinistra sono orientative.");
    await Task.Run((Action)Rileva);
    pc.Text=cpu+"\nRAM "+ram+" GB  •  Video rilevata "+gpu+" MB\n"+scheda;
    foreach(var m in catalogo)modello.Items.Add("Qwen3 "+m[0]+"B   •   "+long.Parse(m[2])/1000000+" MB");
    int i=Indice(ram,gpu);string pref=Path.Combine(dir,"scelta.txt");if(File.Exists(pref))i=int.Parse(File.ReadAllText(pref));
    modello.SelectedIndex=i;Blocco(false);
    if(File.Exists(FileModello(i))||MessageBox.Show("Scaricare e configurare "+modello.Text+" da Hugging Face? Puoi scegliere un altro modello in seguito.","Prima configurazione",MessageBoxButtons.YesNo)==DialogResult.Yes)Configura(null,null);
    else stato.Text="Solo schede   •   Premi Configura Qwen per attivare la chat";
   }catch(Exception ex){stato.Text="Solo schede";Riga("AVVISO",ex.Message);Blocco(false);}
  };
  FormClosing+=delegate{token.Cancel();Stop();};
 }
}