using System;
using UnityEngine;

namespace GhostGodGo
{
    public partial class BookDesk
    {
        void DrawDesk(ref float y,float x,float w)
        {
            Stamp signed=desk.stamp<0 ? null : file.choices[desk.stamp];
            switch(screen)
            {
                case "Classify":
                    LineOfText(ref y,x,w,"RECOMMENDATION    /    "+desk.names[0],14,Ink);
                    LineOfText(ref y,x,w,file.prompt,30,Ink,true);
                    LineOfText(ref y,x,w,"The stamp signs a fictional recommendation in your name.",17,Ink);
                    for(int i=0;i<file.choices.Length;i++)
                    {
                        int n=i; Stamp choice=file.choices[i];
                        Button(ref y,x,w,choice.label+"   ·   "+choice.entry,()=>Sign(n));
                    }
                    Button(ref y,x,w,"Read the evidence again",()=>OpenEvidence(false)); break;
                case "Report":
                    LineOfText(ref y,x,w,"SIGNED FIRST REPORT    /    "+desk.names[0],14,Ink);
                    float elapsed=Time.unscaledTime-stampTime;
                    LineOfText(ref y,x,w,signed.label.ToUpperInvariant(), !reduced && elapsed<.18f ? 39 : 34, Red,true);
                    LineOfText(ref y,x,w,signed.entry,20,Ink);
                    Button(ref y,x,w,desk.Reader==0?"Set the report aside for your second reading":"Pass the ledger to "+desk.names[desk.Reader],()=>{Cue("page");Persist("Review");},true);break;
                case "Review":
                    LineOfText(ref y,x,w,"FOR "+desk.names[desk.Reader]+"    /    FIRST REPORT",14,Ink);
                    LineOfText(ref y,x,w,signed.label,36,Ink,true);
                    LineOfText(ref y,x,w,signed.entry,22,Ink);
                    LineOfText(ref y,x,w,"Signed by "+desk.names[0],16,Ink);
                    Button(ref y,x,w,"Lift the report and reopen the evidence",()=>OpenEvidence(true),true); break;
                case "Annotate":
                    LineOfText(ref y,x,w,"MARGIN    /    "+desk.names[desk.Reader],14,Ink);
                    LineOfText(ref y,x,w,"What belongs beside the first report?",32,Ink,true);
                    LineOfText(ref y,x,w,signed.entry,18,Ink);
                    for(int i=0;i<file.annotations.Length;i++)
                    {
                        int n=i; Annotation a=file.annotations[n];
                        LineOfText(ref y,x,w,"Leaf "+(a.page+1)+"    ·    "+a.text,17,Ink);
                        Button(ref y,x,w,"Sign for "+a.label,()=>PutAnnotation(n));
                    }
                    Button(ref y,x,w,"Read the leaves again",()=>OpenEvidence(true)); break;
                case "Supplement":
                    LineOfText(ref y,x,w,"SUPPLEMENT    /    "+desk.names[desk.Indexer],14,Ink);
                    LineOfText(ref y,x,w,file.supplement.label,14,Ink);
                    LineOfText(ref y,x,w,file.supplement.title,32,Ink,true);
                    LineOfText(ref y,x,w,file.supplement.text,19,Ink);
                    LineOfText(ref y,x,w,file.supplement.source,14,Ink);
                    LineOfText(ref y,x,w,file.supplement.question,22,Ink,true);
                    for(int i=0;i<file.supplement.options.Length;i++)
                    {
                        int n=i; Button(ref y,x,w,file.supplement.options[i].label,()=>Bind(n));
                    }
                    break;
                case "Ledger":
                    LineOfText(ref y,x,w,"BOUND LEDGER    /    HIRATSUKA, 1878",14,Ink);
                    LineOfText(ref y,x,w,file.title,38,Ink,true);
                    LineOfText(ref y,x,w,"The local account",23,Ink,true);
                    LineOfText(ref y,x,w,file.account,17,Ink);
                    LineOfText(ref y,x,w,"First recommendation   ·   "+desk.names[0],18,Ink);
                    LineOfText(ref y,x,w,signed.label+"   /   "+signed.entry,19,Red);
                    LineOfText(ref y,x,w,"What the heading leaves out",22,Ink,true);
                    LineOfText(ref y,x,w,signed.omission,18,Ink);
                    LineOfText(ref y,x,w,"Signed margin   ·   "+desk.names[desk.Reader],18,Ink);
                    Annotation a1=file.annotations[desk.annotation];
                    LineOfText(ref y,x,w,a1.text+"   (Leaf "+(a1.page+1)+")",18,Ink);
                    LineOfText(ref y,x,w,"Cross-reference   ·   "+desk.names[desk.Indexer],18,Ink);
                    LineOfText(ref y,x,w,file.supplement.options[desk.supplement].entry,18,Ink);
                    LineOfText(ref y,x,w,"Historian’s note",24,Ink,true);
                    LineOfText(ref y,x,w,file.outcome,17,Ink);
                    LineOfText(ref y,x,w,file.source,14,Ink);
                    LineOfText(ref y,x,w,file.supplement.source,14,Ink);
                    LineOfText(ref y,x,w,"Ready for "+desk.names[desk.Binder]+" to close the book.",17,Ink);
                    Button(ref y,x,w,"Return to cover",()=>Go("Cover"),true);
                    Button(ref y,x,w,"Book ribbon",OpenSettings); break;
            }
        }

        [Serializable] public class CollectionEntry { public string id, title, credit, role, context, crop, url, license; }
        [Serializable] public class Catalogue { public CollectionEntry[] works; }
        Catalogue catalogue;
        Catalogue ArtCatalogue()
        {
            if(catalogue==null) catalogue=JsonUtility.FromJson<Catalogue>(Resources.Load<TextAsset>("Catalogue").text);
            return catalogue;
        }
        void DrawSettings(ref float y,float x,float w)
        {
            if(screen=="Credits")
            {
                LineOfText(ref y,x,w,"Collection catalogue",32,Ink,true);
                foreach(CollectionEntry entry in ArtCatalogue().works)
                {
                    LineOfText(ref y,x,w,entry.title,24,Ink,true);
                    LineOfText(ref y,x,w,entry.role+"    /    "+entry.context,17,Ink);
                    LineOfText(ref y,x,w,entry.credit+"  "+entry.license+"  "+entry.crop,14,Ink);
                    string url=entry.url;
                    Button(ref y,x,w,"Collection record",()=>Application.OpenURL(url));
                }
                LineOfText(ref y,x,w,"The fictional clerk portrait was made with AI. Codex and its assistants developed this slice and arranged Evening Register, an original game score. Page, die and stamp effects were synthesized for the game.",17,Ink);
                LineOfText(ref y,x,w,"Text uses Noto Serif and an adaptation of Droid Sans with CJK fallback. Font licenses accompany the project and Web build.",14,Ink);
                Button(ref y,x,w,"Return to ribbon",()=>Go("Settings"),true);
                return;
            }
            LineOfText(ref y,x,w,"Book ribbon",32,Ink,true);
            LineOfText(ref y,x,w,"Roll, read three leaves, stamp a recommendation and hand the file to its next reader. Lift the report to read the sources again. Sign what it leaves out, then index the supplement.",18,Ink);
            Button(ref y,x,w,muted?"Sound · muted":"Sound · on",()=>{muted=!muted;StartMusic();Preferences();});
            LineOfText(ref y,x,w,"Volume    "+Mathf.RoundToInt(volume*100)+"%",17,Ink);
            Button(ref y,x,w,"Softer",()=>{volume=Mathf.Max(0,volume-.1f);Preferences();});
            Button(ref y,x,w,"Louder",()=>{volume=Mathf.Min(1,volume+.1f);Preferences();});
            Button(ref y,x,w,reduced?"Motion · reduced":"Motion · full",()=>{reduced=!reduced;Preferences();});
            Button(ref y,x,w,"Art and music credits",()=>Go("Credits"));
            Button(ref y,x,w,"Close ribbon",()=>Go(returnTo),true);
        }
    }
}
