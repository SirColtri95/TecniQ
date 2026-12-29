using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;

partial class TecniQ {
 const string CeiComunicato="https://www.ceinorme.it/pubblicata-la-nuova-edizione-della-norma-cei-64-8/";
 const string IndiceCei="5|Indice generale|indice capitoli\n36|1 • Ambito e principi|principi scopo\n60|21 • Definizioni e impianto|definizioni caratteristiche\n90|31 • Alimentazione|alimentazione struttura\n110|41 • Protezione dai contatti|contatti differenziale protezione\n235|52 • Condutture|cavi condutture posa\n372|61 • Verifiche iniziali|verifiche collaudo\n413|701 • Bagni e docce|bagno bagni doccia docce vasca presa prese\n430|702 • Piscine|piscina piscine fontane\n458|704 • Cantieri|cantiere cantieri provvisori\n493|710 • Locali medici|medici medico ospedale\n532|712 • Fotovoltaico|fotovoltaico pannelli solari\n653|753 • Riscaldamento elettrico|riscaldamento pavimento";
 static bool ElettricoStorico(string q){
  return !Allarme(q)&&Rx(q,@"\b64\s*[-_/ ]\s*8\b")&&Rx(q,@"\b(2007|storic\w*|archivio)\b");
 }
 static string[] VociCei(string q){
  var parole=Regex.Split(q.ToLowerInvariant(),@"\W+").Where(w=>w.Length>=3&&w!="cei"&&w!="2007").ToArray();
  return IndiceCei.Split('\n').OrderByDescending(l=>parole.Count(w=>l.ToLowerInvariant().Contains(w))).ToArray();
 }
 static bool TestCei(){
  return ElettricoStorico("CEI 64-8:2007")&&!ElettricoStorico("CEI 64-8:2024")&&
   VociCei("bagno")[0].StartsWith("413|")&&VociCei("cantiere")[0].StartsWith("458|")&&
   VociCei("fotovoltaico")[0].StartsWith("532|")&&IndiceCei.Split('\n').All(l=>int.Parse(l.Split('|')[0])<=708);
 }
 void StoricoCei(string iniziale){
  string conf=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"TecniQ","Cei2007.txt");
  using(var f=new Form{Text="TecniQ • Archivio storico elettrico",ClientSize=new Size(780,525),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,BackColor=sfondo,ForeColor=Color.White,Font=Font}){
   var titolo=new Label{Left=20,Top=15,Width=745,Height=27,Text="CEI 64-8   /   6ª edizione 2007   •   708 pagine   •   Solo consultazione storica",ForeColor=menta};
   var info=new Label{Left=20,Top=49,Width=740,Height=50,Text="Indice tematico del volume del 2007. Non usarlo per nuovi lavori. I numeri indicano le pagine del PDF, non quelle stampate. Il documento non viene trasmesso a Qwen."};
   var filtro=new TextBox{Left=20,Top=103,Width=735,Text=iniziale,MaxLength=150};
   var elencoCei=new ListBox{Left=20,Top=142,Width=735,Height=212,BackColor=pannello,ForeColor=Color.White};
   var nota=new Label{Left=20,Top=363,Width=740,Height=60};
   Func<int,int,string,Button> button=(x,w,t)=>new Button{Left=x,Top=442,Width=w,Height=44,Text=t,FlatStyle=FlatStyle.Flat,BackColor=pannello,ForeColor=Color.White};
   var locale=button(20,162,"Collega PDF locale");
   var apri=button(190,166,"Apri riferimento");
   var scollega=button(364,148,"Scollega PDF");
   var attuale=button(520,235,"CEI • Edizione 2024");
   string[] voci=null;
   Func<string> file=delegate{
    if(!File.Exists(conf))return "";
    string p=File.ReadAllText(conf);
    return Regex.IsMatch(p,@"^[A-Za-z]:\\")&&p.EndsWith(".pdf",StringComparison.OrdinalIgnoreCase)&&File.Exists(p)?p:"";
   };
   Action statoCei=delegate{
    if(elencoCei.SelectedIndex<0)return;
    string pagina=voci[elencoCei.SelectedIndex].Split('|')[0];string p=file();
    nota.Text="Pagina PDF "+pagina+"   •   "+(p==""?"Collega una copia autorizzata del volume oppure apri il collegamento nel browser.":Path.GetFileName(p)+" — Se il lettore apre la copertina, digita il numero di pagina.");
    scollega.Enabled=File.Exists(conf);
   };
   Action aggiornaCei=delegate{
    voci=VociCei(filtro.Text);elencoCei.Items.Clear();
    foreach(string r in voci){var v=r.Split('|');elencoCei.Items.Add("Pagina "+v[0]+"     /     "+v[1]);}
    elencoCei.SelectedIndex=0;
   };
   elencoCei.SelectedIndexChanged+=delegate{statoCei();};filtro.TextChanged+=delegate{aggiornaCei();};
   locale.Click+=delegate{
    using(var dlg=new OpenFileDialog{Filter="PDF (*.pdf)|*.pdf",Title="Scegli la tua copia CEI 64-8 del 2007"}){
     if(dlg.ShowDialog(f)!=DialogResult.OK)return;
     try{
      if(!Regex.IsMatch(dlg.FileName,@"^[A-Za-z]:\\")||!dlg.FileName.EndsWith(".pdf",StringComparison.OrdinalIgnoreCase))throw new IOException();
      using(var stream=File.OpenRead(dlg.FileName)){var b=new byte[5];if(stream.Read(b,0,5)!=5||System.Text.Encoding.ASCII.GetString(b)!="%PDF-")throw new IOException();}
      Directory.CreateDirectory(Path.GetDirectoryName(conf));File.WriteAllText(conf,dlg.FileName);statoCei();
     }catch{MessageBox.Show("Non posso collegare il PDF. Verifica file e percorso locale.");}
    }
   };
   scollega.Click+=delegate{try{File.Delete(conf);statoCei();}catch{MessageBox.Show("Impossibile rimuovere il collegamento.");}};
   apri.Click+=delegate{
    string p=file();if(p!=""){Apri(p);return;}
    string page=voci[elencoCei.SelectedIndex].Split('|')[0];
    if(MessageBox.Show("Aprire il PDF storico del 2007 su emmeaservizinnovativi.it? È una fonte esterna al CEI.","Documento esterno",MessageBoxButtons.YesNo)==DialogResult.Yes)Apri("https://www.emmeaservizinnovativi.it/wp-content/uploads/2017/09/CEI-64_8_2007.pdf#page="+page);
   };
   attuale.Click+=delegate{Apri(CeiComunicato);};
   f.Controls.AddRange(new Control[]{titolo,info,filtro,elencoCei,nota,locale,apri,scollega,attuale});
   aggiornaCei();f.AcceptButton=apri;f.ShowDialog(this);
  }
 }
}