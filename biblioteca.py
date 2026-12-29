"""Scarica fonti normative pubbliche. Salva testi normalizzati e provenienza."""
import re, json, zipfile, io, datetime, time
from pathlib import Path
from concurrent.futures import ThreadPoolExecutor
import requests
from bs4 import BeautifulSoup
from xml.etree import ElementTree as ET
oggi=datetime.datetime.now(datetime.timezone.utc).date().isoformat()
base='https://api.normattiva.it/t/normattiva.api/bff-opendata/v1/api/v1/'
dest=Path("Biblioteca")
dest.mkdir(exist_ok=True)
righe=[]
def pulisci(t):
    return ' '.join(t.replace('|','/').replace('\x00',' ').split())
def salva(cat,titolo,sigla,keys,url,testo,fonte,urn=''):
    testo='\n'.join(pulisci(x) for x in testo.splitlines() if pulisci(x))
    if len(testo)<70:return
    nome='atto%05d.txt'%len(righe)
    (dest/nome).write_text(fonte+' • acquisizione UTC '+oggi+'\n'+url+'\n\n'+testo,encoding='utf-8')
    righe.append('|'.join([cat,pulisci(titolo)[:170],pulisci(sigla),keys.lower(),pulisci(testo)[:460]+'…',url,nome,urn]))
eu="""Climatizzazione|32024R0573|Gas fluorurati|refrigerant fgas fluorurat
Climatizzazione|32024R2215|Certificazione refrigerazione|patentino frigorifer certificaz
Idraulica|32020L2184|Acqua potabile|potabile legionella
Idraulica|32024L3019|Acque reflue urbane|fognatur depuraz
Edilizia|32024R3110|Prodotti da costruzione|marcatura materiali
Edilizia|32008L0098|Gestione dei rifiuti|rifiut macerie
Edilizia|32024L1275|Prestazione energetica degli edifici|ape epbd riqualificaz
Riscaldamento|32023L1791|Efficienza energetica|efficienza energetica
Riscaldamento|32013R0813|Progettazione ecocompatibile del riscaldamento|caldai generatore
Riscaldamento|32013R0814|Scaldacqua e accumuli|scaldacqua accumulo
Gas|32016R0426|Apparecchi a gas|apparecch combustibil
Elettrico|32014L0035|Bassa tensione|tensione elettric
Elettrico|32014L0030|Compatibilità elettromagnetica|elettromagnetic
Elettrico|32018L2001|Fonti rinnovabili|fotovoltaic rinnovabil
Sicurezza|31992L0057|Cantieri temporanei e mobili|cantier pontegg
Sicurezza|32016R0425|Dispositivi di protezione individuale|dpi imbracatur
Sicurezza|32009L0148|Esposizione ad amianto|amianto eternit
Sicurezza|32023L2668|Modifiche alla disciplina amianto|amianto fibre
Sicurezza|32014L0068|Attrezzature a pressione|pression recipient
Sicurezza|32014L0034|Atmosfere esplosive|atex esplosiv
Sicurezza|32006L0042|Direttiva macchine|macchin
Sicurezza|32023R1230|Regolamento macchine|macchin
Certificazioni|32017R1369|Etichettatura energetica|etichett energetic
Climatizzazione|32012R0206|Condizionatori e ventilatori|condizionator ventilator"""
def unione(line):
    cat,id,tit,k=line.split('|')
    u='https://eur-lex.europa.eu/legal-content/IT/TXT/HTML/?uri=CELEX:'+id
    try:
        r=requests.get(u,timeout=22)
        r.raise_for_status()
        soup=BeautifulSoup(r.content,'html.parser',from_encoding='utf-8')
        for tag in soup(['script','style','nav']):tag.decompose()
        testo=soup.get_text('\n',strip=True)
        if len(testo)<3500 or not re.search(r'articolo\s+1\b',testo,re.I):
            print('UE esclusa',id,len(testo),testo[:50])
            return
        return cat,tit,'UE '+id[1:5]+'/'+str(int(id[6:]))+' • '+id,k,u,testo,'EUR-Lex • Unione europea • versione pubblicata, non consolidata • testo estratto, consultare originale per tabelle e allegati'
    except Exception as e: print('UE',id,str(e)[:90])
with ThreadPoolExecutor(3) as pool:
    for row in pool.map(unione,eu.splitlines()):
        if row:salva(*row)
print('FONTI UE',len(righe),flush=True)
atti="""Sicurezza|D.Lgs. 81/2008|decreto.legislativo:2008-04-09;81|1-4 15 17-21 26-31 34 36-37 41 43-46 64 69-87 88-104 105-126 131-140 146 150-156 246-261|sicurezza
Edilizia|DPR 380/2001|decreto.del.presidente.della.repubblica:2001-06-06;380|1-24 6bis 23bis 23ter 24 27 31-37 36bis 34bis 34ter 44 52 64 65 67 77 79 83 93 94 94bis|edilizia
Riscaldamento|DPR 74/2013|decreto.del.presidente.della.repubblica:2013-04-16;74|1-12|riscaldamento
Riscaldamento|D.Lgs. 192/2005|decreto.legislativo:2005-08-19;192|1-17|energetica
Riscaldamento|D.Lgs. 102/2014|decreto.legislativo:2014-07-04;102|1-16|energia
Idraulica|D.Lgs. 18/2023|decreto.legislativo:2023-02-23;18|1-26|potabile
Elettrico|DPR 462/2001|decreto.del.presidente.della.repubblica:2001-10-22;462|1-9|terra
Elettrico|L. 186/1968|legge:1968-03-01;186|1-2|elettrico
Gas|L. 1083/1971|legge:1971-12-06;1083|1-6|gas
Climatizzazione|DPR 146/2018|decreto.del.presidente.della.repubblica:2018-11-16;146|1-23|fluorurati
Sicurezza|DPR 151/2011|decreto.del.presidente.della.repubblica:2011-08-01;151|1-12|incendi
Urbanistica|D.Lgs. 42/2004|decreto.legislativo:2004-01-22;42|10 12 20-23 29 136 142 146 149 167 181|paesaggio
Urbanistica|DPR 31/2017|decreto.del.presidente.della.repubblica:2017-02-13;31|1-17|paesaggistica
Edilizia|D.Lgs. 152/2006|decreto.legislativo:2006-04-03;152|74 100 101 103 104 107 124 183-190 192 193 208 212 230 256 258|ambiente
Edilizia|L. 13/1989|legge:1989-01-09;13|1-12|barriere
Certificazioni|DPR 75/2013|decreto.del.presidente.della.repubblica:2013-04-16;75|1-7|certificatore
Urbanistica|L. 241/1990|legge:1990-08-07;241|1 2 3 6 10 14 19 20 22 25|procedimento"""
diz={}
for ln in atti.splitlines():
    cat,sigla,u,_,tag=ln.split('|')
    data,num=u.split(':')[-1].split(';')
    diz[data.replace('-','')+'_'+num]=(cat,sigla,'urn:nir:stato:'+u,tag)
diz.update({'20080122_37':('Certificazioni','DM 37/2008','urn:nir:ministero.sviluppo.economico:decreto:2008-01-22;37','impianti'),
 '19890614_236':('Edilizia','DM 236/1989','urn:nir:ministero.lavori.pubblici:decreto:1989-06-14;236','accessibilita'),
 '20211108_199':('Elettrico','D.Lgs. 199/2021','urn:nir:stato:decreto.legislativo:2021-11-08;199','rinnovabili'),
 '20060308_139':('Sicurezza','D.Lgs. 139/2006','urn:nir:stato:decreto.legislativo:2006-03-08;139','incendi'),
 '20230331_36':('Edilizia','D.Lgs. 36/2023','urn:nir:stato:decreto.legislativo:2023-03-31;36','appalti'),
 '19930826_412':('Riscaldamento','DPR 412/1993','urn:nir:stato:decreto.del.presidente.della.repubblica:1993-08-26;412','termici'),
 '20170613_120':('Edilizia','DPR 120/2017','urn:nir:stato:decreto.del.presidente.della.repubblica:2017-06-13;120','scavo'),
 '19960724_503':('Edilizia','DPR 503/1996','urn:nir:stato:decreto.del.presidente.della.repubblica:1996-07-24;503','barriere')})
def testo(x):return pulisci(' '.join(x.itertext()))
ns='{http://docs.oasis-open.org/legaldocml/ns/akn/3.0}'
seen=set()
for col in ['Testi Unici','Regolamenti ministeriali','Regolamenti governativi','Codici','Decreti Legislativi']:
    try:
        r=requests.get(base+'collections/download/collection-preconfezionata',params={'nome':col,'formato':'AKN','formatoRichiesta':'V'},timeout=125)
        z=zipfile.ZipFile(io.BytesIO(r.content))
        for p in sorted(z.namelist(),reverse=True):
            m=re.search(r'_(\d{8}_\d+)/(\d{4}-\d\d-\d\d)_([A-Za-z0-9]+)_',p)
            if not m or m[1] not in diz or m[1] in seen or not p.endswith('.xml'):continue
            cat,sigla,u,tag=diz[m[1]]
            try:xml=ET.fromstring(z.read(p))
            except ET.ParseError:
                print('XML escluso',p,flush=True)
                continue
            url='https://www.normattiva.it/atto/caricaDettaglioAtto?atto.codiceRedazionale='+m[3]+'&atto.dataPubblicazioneGazzetta='+m[2]
            fonte='Normattiva Open Data • CC BY 4.0 https://creativecommons.org/licenses/by/4.0/ • estrazione testuale AKN, verificare tabelle e allegati sul portale • '+p
            start=len(righe)
            for art in xml.findall('.//'+ns+'body//'+ns+'article'):
                num=art.find(ns+'num')
                if num is None:continue
                n=re.search(r'(\d+)(?:\s*-\s*([a-z]+))?',testo(num),re.I)
                if not n:continue
                heading=art.find(ns+'heading')
                titolo=testo(heading) if heading is not None else testo(art)[:110]
                corpo=testo(art)
                if 'abrogato' in titolo.lower() or len(corpo)<70:continue
                ident=n[1]+(n[2] or '')
                keys=' '.join(re.findall('[a-zàèìòù]{5,}',titolo.lower())[:14])
                salva(cat,titolo,sigla+' art. '+ident,keys or tag,url,corpo,fonte,u+'~art'+ident)
            if len(righe)>start:
                print('ATTO',sigla,len(righe)-start,flush=True)
                seen.add(m[1])
                (dest/(m[1]+'.xml')).write_bytes(z.read(p))
        print('FONTI',col,len(righe),flush=True)
    except Exception as e: print('COLLEZIONE',col,str(e)[:150],flush=True)
(dest/'indice.txt').write_text('\n'.join(righe),encoding='utf-8')
print('FONTI totale',len(righe),len(seen),flush=True)
if len(righe)<150 or '20080122_37' not in seen: raise RuntimeError('Copertura insufficiente')
