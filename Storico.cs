using System;
using System.IO;
using System.Net;
using System.Text;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Threading;

partial class TecniQ {
 const string Allegato93="https://www.gazzettaufficiale.it/atto/serie_generale/caricaArticolo?art.progressivo=1&art.idArticolo=1&art.versione=1&art.codiceRedazionale=093A2626&art.dataPubblicazioneGazzetta=1993-05-03&art.idGruppo=0&art.idSottoArticolo1=10&art.idSottoArticolo=1&art.flagTipoArticolo=1";
 const string Sup93="https://www.gazzettaufficiale.it/eli/gu/1993/05/03/101/so/43/sg/pdf";
 const string Sup06="https://www.gazzettaufficiale.it/eli/gu/2006/04/15/89/so/97/sg/pdf";
 static readonly string[] guUrl={Allegato93,Allegato93.Replace("progressivo=1","progressivo=2"),Sup93,Sup06};
 static readonly string[] guFile={"1993-parte-1.txt","1993-parte-2.txt","GU-1993-SO43.pdf","GU-2006-SO97.pdf"};
 static readonly string guDir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"TecniQ","Storico7129");
 static string GuPath(int i){return Path.Combine(guDir,guFile[i]);}
 static bool Storica(string t){
  return !Allarme(t)&&Rx(t,@"\b7129\b")&&Rx(t,@"\b(1992|1993|2001|2006|storic\w*|gazzetta|archivio)\b");
 }
 static string Decodifica(byte[] b){
  string html;
  try{html=new UTF8Encoding(false,true).GetString(b);}catch(DecoderFallbackException){html=Encoding.GetEncoding(1252).GetString(b);}
  var pre=Regex.Matches(html,@"(?is)<pre\b[^>]*>(.*?)</pre>");
  if(pre.Count>0)html=String.Join("\n",pre.Cast<Match>().Select(m=>m.Groups[1].Value));
  html=Regex.Replace(html,@"(?is)<(script|style|head)\b[^>]*>.*?</\1\s*>","");
  html=Regex.Replace(html,@"(?i)<br\s*/?>|</(?:p|div)>","\n");
  return WebUtility.HtmlDecode(Regex.Replace(html,@"</?[a-zA-Z][^<>]*>","")).Replace("\r","").Trim();
 }
 static bool Valido(int i,byte[] b){
  if(i>=2)return b.Length>100000&&Encoding.ASCII.GetString(b,0,5)=="%PDF-"&&Encoding.ASCII.GetString(b,b.Length-2048,2048).Contains("%%EOF");
  var t=Encoding.UTF8.GetString(b);
  return i==0?t.Length>45000&&t.Contains("7129")&&Rx(t,"impianti interni"):t.Length>22000&&Rx(t,@"evacuazione\s+dei\s+prodotti")&&t.Contains("85");
 }
 static void Acquisisci(int i,bool refresh,CancellationToken cancel){
  Directory.CreateDirectory(guDir);
  string path=GuPath(i);
  if(!refresh&&File.Exists(path)&&Valido(i,File.ReadAllBytes(path)))return;
  var req=(HttpWebRequest)WebRequest.Create(guUrl[i]);
  req.Timeout=45000;req.ReadWriteTimeout=45000;req.AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate;
  req.UserAgent="TecniQ/0.4.3";req.MaximumAutomaticRedirections=4;
  using(var reg=cancel.Register(req.Abort))
  using(var response=(HttpWebResponse)req.GetResponse())
  using(var input=response.GetResponseStream())
  using(var ms=new MemoryStream()){
   if(response.ResponseUri.Scheme!="https"||response.ResponseUri.Host!="www.gazzettaufficiale.it")throw new IOException("Origine inattesa.");
   byte[] buffer=new byte[65536];int n;
   while((n=input.Read(buffer,0,buffer.Length))>0){
    cancel.ThrowIfCancellationRequested();ms.Write(buffer,0,n);
    if(ms.Length>120*1024*1024)throw new IOException("Documento troppo grande.");
   }
   var b=ms.ToArray();
   if(i<2)b=Encoding.UTF8.GetBytes(Decodifica(b));
   if(!Valido(i,b))throw new IOException("Documento incompleto: "+guFile[i]+" ("+b.Length+" byte).");
   string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
   try{File.WriteAllBytes(tmp,b);if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);}
   finally{if(File.Exists(tmp))File.Delete(tmp);}
  }
 }
 static int TestStorico(){
  var report=new StringBuilder();int errori=0;
  if(!Storica("UNI 7129:1992")||Storica("UNI 7129:2015")||Storica("odore di gas UNI 7129:1992"))return 15;
  for(int i=0;i<4;i++){
   try{
    Acquisisci(i,true,CancellationToken.None);
    Acquisisci(i,false,CancellationToken.None);
    report.AppendLine("STORICO "+guFile[i]+" "+new FileInfo(GuPath(i)).Length);
   }catch(Exception e){report.AppendLine("STORICO "+guFile[i]+" "+e.Message);errori++;}
  }
  File.WriteAllText("verifica-storico.txt",report.ToString());return errori;
 }
 void Storico7129(string iniziale){
  using(var f=new Form{Text="TecniQ • Archivio storico UNI-CIG 7129",ClientSize=new Size(942,650),StartPosition=FormStartPosition.CenterParent,MinimumSize=new Size(800,590),BackColor=sfondo,ForeColor=Color.White,Font=Font})
  using(var stop=new CancellationTokenSource()){
   var tit=new Label{Left=18,Top=14,Width=900,Height=27,Text="UNI-CIG 7129:1992   /   DM 21 aprile 1993   /   Allegato 1, parti 1 e 2",ForeColor=menta};
   var avviso=new Label{Left=18,Top=42,Width=900,Height=45,Text="Edizione storica superata. Non usarla per decidere lavori attuali. Per disegni, formule e tabelle controlla il PDF del 1993. Il PDF 2006 contiene anche la successiva edizione 2001.",Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top};
   var filtro=new TextBox{Left=18,Top=96,Width=335,Text=iniziale,MaxLength=150};
   Func<int,int,int,string,Button> btn=(x,y,w,t)=>new Button{Left=x,Top=y,Width=w,Height=35,Text=t,BackColor=pannello,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
   var cerca=btn(362,90,116,"Successivo");
   var origine=btn(487,90,125,"Fonte GU");
   var aggiorna=btn(620,90,135,"Aggiorna");
   var corpo=new RichTextBox{Left=18,Top=139,Width=905,Height=392,ReadOnly=true,DetectUrls=false,Font=new Font("Consolas",10),WordWrap=false,BackColor=pannello,ForeColor=Color.White,BorderStyle=BorderStyle.None,HideSelection=false,Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top|AnchorStyles.Bottom};
   var msg=new Label{Left=18,Top=544,Width=905,Height=44,Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Bottom};
   var pdf=btn(18,594,220,"1993 • PDF con figure");
   var pdf2=btn(249,594,210,"2006 • PDF integrale");
   var cart=btn(470,594,220,"Apri cartella locale");
   foreach(var b in new[]{pdf,pdf2,cart})b.Anchor=AnchorStyles.Bottom|AnchorStyles.Left;
   f.Controls.AddRange(new Control[]{tit,avviso,filtro,cerca,origine,aggiorna,corpo,msg,pdf,pdf2,cart});
   int separatore=Int32.MaxValue;
   Action mostra=delegate{
    string a=File.Exists(GuPath(0))?File.ReadAllText(GuPath(0)):"Parte 1 non disponibile";
    string b=File.Exists(GuPath(1))?File.ReadAllText(GuPath(1)):"Parte 2 non disponibile";
    corpo.Text="PARTE 1\n\n"+a+"\n\nPARTE 2\n\n"+b;
    separatore=corpo.Text.IndexOf("\n\nPARTE 2\n\n",StringComparison.Ordinal);
    if(separatore<0)separatore=a.Length+9;
   };
   cerca.Click+=delegate{
    string k=filtro.Text.Trim();if(k=="")return;
    var espressione=String.Join(@"\s+",Regex.Split(k,@"\s+").Select(x=>Regex.Escape(x)));
    var rx=new Regex(espressione,RegexOptions.IgnoreCase,TimeSpan.FromSeconds(1));
    try{
     var match=rx.Match(corpo.Text,corpo.SelectionStart+corpo.SelectionLength);
     if(!match.Success)match=rx.Match(corpo.Text);
     if(!match.Success){msg.Text="Nessuna occorrenza. Prova con una parola più breve.";return;}
     corpo.Select(match.Index,match.Length);corpo.ScrollToCaret();
     msg.Text="Parte "+(match.Index<separatore?"1":"2")+" • Riga locale "+(1+corpo.GetLineFromCharIndex(match.Index))+" • Premi Invio per proseguire.";
    }catch(RegexMatchTimeoutException){msg.Text="Usa una ricerca più breve.";}
   };
   f.AcceptButton=cerca;
   origine.Click+=delegate{Apri(guUrl[corpo.SelectionStart<separatore?0:1]);};
   cart.Click+=delegate{Directory.CreateDirectory(guDir);Apri(guDir);};
   pdf.Click+=delegate{Apri(File.Exists(GuPath(2))?GuPath(2):Sup93);};
   pdf2.Click+=delegate{Apri(File.Exists(GuPath(3))?GuPath(3):Sup06);};
   Func<bool,Task> carica=async refresh=>{
    aggiorna.Enabled=false;string mancanti="";
    for(int i=0;i<4;i++){
     if(stop.IsCancellationRequested)return;
     int k=i;msg.Text="Controllo "+guFile[k]+" • "+(i+1)+" di 4";
     try{await Task.Run(()=>Acquisisci(k,refresh,stop.Token));}
     catch{mancanti+=guFile[k]+" ";}
     if(f.IsDisposed||stop.IsCancellationRequested)return;
     if(i==1)mostra();
    }
    aggiorna.Enabled=true;
    msg.Text=mancanti==""?"Archivio disponibile offline. Acquisizione del testo: "+File.GetLastWriteTime(GuPath(0)).ToString("g"):"Controllo non riuscito: "+mancanti+"• Eventuali copie precedenti conservate.";
    if(iniziale!=""&&!refresh&&mancanti=="")cerca.PerformClick();
   };
   f.FormClosing+=delegate{stop.Cancel();};
   f.Shown+=async delegate{await carica(false);};
   aggiorna.Click+=async delegate{await carica(true);};
   f.ShowDialog(this);
  }
 }
}