using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Diagnostics;

class TecniQ : Form {
 static string[][] dati;
 static int Punti(string[] r,string q){
  return Regex.Split(q.ToLowerInvariant(),@"\W+").Distinct().Count(w=>r[3].Split(' ').Any(k=>w.StartsWith(k)) || (w.Length>=3 && !(" per con una del della alla che ").Contains(" "+w+" ") && (r[0]+" "+r[2]).ToLowerInvariant().Contains(w)));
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
   return Cerca("astronomia",0,"").Length;
  }
  Application.EnableVisualStyles(); Application.Run(new TecniQ()); return 0;
 }
 Color navy=Color.FromArgb(18,39,62), teal=Color.FromArgb(0,113,102);
 T Add<T>(T c,int x,int y,int w,int h,string t) where T:Control{
  c.SetBounds(x,y,w,h); c.Text=t; Controls.Add(c);return c;
 }
 Button Bottone(string t,int x,int y,int w){
  var b=Add(new Button(),x,y,w,42,t); b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.BackColor=teal;b.ForeColor=Color.White;return b;
 }
 TecniQ(){
  Text="TecniQ   /   0.1.0 Alpha";Font=new Font("Segoe UI",11); ForeColor=navy;
  BackColor=Color.FromArgb(243,247,249);ClientSize=new Size(966,620);
  FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
  var top=Add(new Label(),0,0,966,70,"   TecniQ     /     Guida tecnica"); top.Font=new Font(Font.FontFamily,18,FontStyle.Bold);top.BackColor=navy;top.ForeColor=Color.White;top.TextAlign=ContentAlignment.MiddleLeft;
  Add(new Label(),26,90,900,26,"Scrivi una domanda o cerca per argomento. Lascia vuoto per sfogliare tutte le schede.");
  var q=Add(new TextBox(),26,126,555,34,"");q.Font=new Font(Font.FontFamily,14);q.MaxLength=300;
  var filtro=Add(new ComboBox(),595,128,201,32,"");filtro.DropDownStyle=ComboBoxStyle.DropDownList;filtro.Items.Add("Tutti i settori");
  foreach(var n in dati.Select(r=>r[0]).Distinct())filtro.Items.Add(n);filtro.SelectedIndex=0;
  var cerca=Bottone("Cerca",810,120,130);AcceptButton=cerca;
  var count=Add(new Label(),26,185,315,26,"");
  var lista=Add(new ListBox(),26,216,320,335,"");lista.IntegralHeight=false;lista.BorderStyle=BorderStyle.None;lista.Font=new Font(Font.FontFamily,10);
  var fonte=Add(new Label(),370,185,575,30,"");fonte.ForeColor=teal;
  var titolo=Add(new Label(),370,224,568,66,"");titolo.Font=new Font(Font.FontFamily,16,FontStyle.Bold);
  var corpo=Add(new Label(),370,295,560,162,"");corpo.Font=new Font(Font.FontFamily,12);
  var apri=Bottone("Apri fonte ufficiale",370,490,240);
  Add(new Label(),26,570,920,42,"Ricerca locale per parole chiave  •  Schede orientative, senza verifica di conformità. Controlla la versione vigente.");
  string[][] righe=null;
  lista.SelectedIndexChanged+=delegate{
   int i=lista.SelectedIndex;if(i<0)return;var r=righe[i];
   titolo.Text=r[1];fonte.Text=r[0]+"   /   "+r[2];corpo.Text=r[4];apri.Text=r[5].Contains("norme.it")||r[5].Contains("uni.com")?"Apri catalogo ufficiale":"Apri testo ufficiale";
  };
  apri.Click+=delegate{try{Process.Start(righe[lista.SelectedIndex][5]);}catch{MessageBox.Show("Impossibile aprire il browser.");}};
  EventHandler aggiorna=delegate{
   righe=Cerca(q.Text,filtro.SelectedIndex,filtro.Text);lista.Items.Clear();
   foreach(var r in righe)lista.Items.Add(" "+r[1]);
   count.Text="SCHEDE   /   "+righe.Length;apri.Visible=righe.Length>0;
   if(apri.Visible)lista.SelectedIndex=0;else{titolo.Text="Nessuna scheda trovata";fonte.Text="";corpo.Text="Prova con meno parole o seleziona tutti i settori.";}
  };
  cerca.Click+=aggiorna;filtro.SelectedIndexChanged+=aggiorna;aggiorna(null,null);
 }
}
