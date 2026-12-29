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
 static int Punti(string[] r,string q){
  return Regex.Split(q.ToLowerInvariant(),@"\W+").Distinct().Count(w=>r[3].Split(' ').Any(k=>(k=="pos"?w==k:w.StartsWith(k))) || (w.Length>=3 && !(" per con una del della alla che ").Contains(" "+w+" ") && (r[0]+" "+r[2]).ToLowerInvariant().Contains(w)));
 }
 static string[][] Cerca(string q,int settore,string nome){
  return dati.Where(r=>settore==0 || r[0]==nome).Where(r=>q.Trim()=="" || Punti(r,q)>0).OrderByDescending(r=>Punti(r,q)).ToArray();
 }
 [STAThread] static int Main(string[] args){
  using(var s=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("fonti.txt")))
   dati=s.ReadToEnd().Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries).Select(l=>l.Trim().Split('|')).ToArray();
  if(args.Contains("--test")){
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
 string[][] schede;bool pronto,occupato;CancellationTokenSource token=new CancellationTokenSource();
 string storico=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"TecniQ","cronologia.txt");
 void Riga(string chi,string testo){
  chat.SelectionStart=chat.TextLength;chat.SelectionColor=menta;chat.AppendText(chi+"\n");
  chat.SelectionColor=Color.White;chat.AppendText(testo+"\n\n");chat.ScrollToCaret();
 }
 void Lista(string testo){
  schede=Cerca(testo,0,"");elenco.Items.Clear();
  foreach(var r in schede)elenco.Items.Add(r[2]);
  if(schede.Length>0)elenco.SelectedIndex=0;
 }
 void Blocco(bool b){occupato=b;modello.Enabled=avvia.Enabled=invia.Enabled=!b;}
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
  Lista(domanda);string passato=chat.Text;if(passato.Length>1300)passato=passato.Substring(passato.Length-1300);
  Riga("TU",domanda);q.Clear();
  var refs=schede.Take(3).ToArray();
  string contesto=String.Join("\n",refs.Select(r=>r[2]+" — "+r[4]));
  if(!pronto){Riga("SOLO SCHEDE",refs.Length>0?contesto:"Nessuna scheda pertinente. Configura Qwen per la chat.");return;}
  Blocco(true);string prima=stato.Text;stato.Text="Qwen sta preparando la risposta…";
  try{
   string s=await Task.Run(()=>Risposta(domanda,contesto,passato,480));
   Riga("TECNIQ   /   IA",s);
   Riga("SCHEDE PROPOSTE  •  DA VERIFICARE",refs.Length==0?"Nessun riscontro locale":String.Join("  ·  ",refs.Select(r=>r[2])));
   File.WriteAllText(storico,chat.Text);
  }catch(Exception ex){Riga("ERRORE",ex.Message+" Puoi riavviare il modello con Configura.");}
  finally{stato.Text=prima;Blocco(false);q.Focus();}
 }
 TecniQ(){
  Text="TecniQ   /   0.2.0 Alpha";Font=new Font("Segoe UI",10);BackColor=sfondo;
  ClientSize=new Size(1020,660);MinimumSize=Size;StartPosition=FormStartPosition.CenterScreen;
  var logo=A(new Label(),22,12,230,50,"TecniQ");logo.Font=new Font(Font.FontFamily,23,FontStyle.Bold);logo.ForeColor=menta;logo.BackColor=sfondo;
  stato=A(new Label(),280,23,715,25,"Rilevamento hardware…");stato.BackColor=sfondo;stato.ForeColor=menta;
  barra=A(new ProgressBar(),280,51,715,5,"");
  modello=A(new ComboBox(),22,80,235,32,"");modello.DropDownStyle=ComboBoxStyle.DropDownList;
  avvia=A(new Button(),22,119,235,36,"Configura Qwen");avvia.Click+=Configura;
  var pc=A(new Label(),22,168,235,95,"");pc.BackColor=sfondo;
  A(new Button(),22,270,235,34,"Tutte le schede").Click+=delegate{Lista("");};
  elenco=A(new ListBox(),22,315,235,164,"");elenco.HorizontalScrollbar=true;elenco.BorderStyle=BorderStyle.None;
  A(new Button(),22,485,235,34,"Leggi scheda").Click+=delegate{if(elenco.SelectedIndex>=0){var r=schede[elenco.SelectedIndex];MessageBox.Show(r[4],r[2]);}};
  A(new Button(),22,526,235,34,"Apri fonte ufficiale").Click+=delegate{if(elenco.SelectedIndex>=0)try{Process.Start(schede[elenco.SelectedIndex][5]);}catch{MessageBox.Show("Browser non disponibile.");}};
  A(new Button(),22,584,235,42,"Cancella conversazione").Click+=delegate{if(!occupato&&MessageBox.Show("Eliminare anche la copia locale?","Cronologia",MessageBoxButtons.YesNo)==DialogResult.Yes){File.Delete(storico);chat.Clear();Lista("");}};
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