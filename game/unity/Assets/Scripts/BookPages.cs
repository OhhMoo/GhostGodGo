using System;
using UnityEngine;

namespace GhostGodGo
{
    public partial class BookDesk
    {
        void DrawCover(ref float y, float x, float w, float available)
        {
            float spine = x+w*.90f;
            Fill(new Rect(spine,0,2,available),Line);
            for (int i=0; i<5; i++)
            {
                float hole=24+i*Mathf.Min(available-65,520)/4;
                Fill(new Rect(spine-3,hole, w*.10f,2),Pale);
                Fill(new Rect(spine-3,hole-2,5,5),Ink);
            }
            y += wide ? 39 : 24;
            float slip = wide ? w*.52f : w*.80f;
            Fill(new Rect(x+4,y+6,slip,wide ? 174 : 140),Ink);
            Fill(new Rect(x,y,slip,wide ? 174 : 140),Paper);
            float sy=y+16, sx=x+16;
            LineOfText(ref sy,sx,slip-32,"MONSTER AFFAIRS BUREAU",13,Ink);
            LineOfText(ref sy,sx,slip-32,"Ghost God Go",wide?44:31,Ink,true);
            LineOfText(ref sy,sx,slip-32,"A picture-board casebook",16,Ink);
            y+=wide?214:178;
            Button(ref y,x,slip,"Open the book",()=>{StartMusic(); Cue("page"); Go("Appointment");});
            if(bookmark!=null) Button(ref y,x,slip,"Continue signed book",()=>{
                StartMusic(); desk=bookmark; Go(desk.phase);
            });
            Button(ref y,x,slip,"Open the roster",()=>{StartMusic(); Go("Roster");});
            Button(ref y,x,slip,"Book ribbon · settings and credits",OpenSettings);
        }

        void DrawOpening(ref float y, float x, float w)
        {
            if (screen=="Appointment")
            {
                float origin=y;
                float imgW=wide ? w*.39f : w;
                float imgH=wide ? 365 : 202;
                Pic(new Rect(x,y,imgW,imgH),"records-clerk");
                if(wide) { x+=imgW+25; w-=imgW+25; } else y+=imgH+14;
                LineOfText(ref y,x,w,"TOKYO PREFECTURE    •    JUNE 1912",13,Ink);
                LineOfText(ref y,x,w,"Your appointment",36,Ink,true);
                LineOfText(ref y,x,w,"You are a clerk in the fictional Monster Affairs Bureau. On your desk lie a print of a ghost, a pilgrim’s account and a shrine register. Which part of each story will the next clerk find in your ledger?",19,Ink);
                Button(ref y,x,w,"Turn the page",()=>{Cue("page"); practice=0; Go("Practice");},true);
                y=Mathf.Max(y,origin+imgH);
            }
            else if(screen=="Practice")
            {
                LineOfText(ref y,x,w,"ON THE PRACTICE SHEET",13,Ink);
                LineOfText(ref y,x,w,"Three marks on paper",36,Ink,true);
                string[] instruction={"Roll the die and follow your paper piece to a landing.","Open the file and inspect the pictures and their sources.","Press the stamp to leave a recommendation. The next reader can lift the sheet and add a detail."};
                string[] actions={"Roll the practice die","Lift the practice leaf","Try the stamp"};
                LineOfText(ref y,x,w,practice<3 ? instruction[practice] : "Your practice mark has dried. Sign the roster to start a fresh book.",19,Ink);
                if(practice<3) Button(ref y,x,w,actions[practice],()=>{Cue(practice==0?"die":practice==1?"page":"stamp");practice++;},true);
                Button(ref y,x,w,practice<3?"Skip practice and sign":"Sign the roster",()=>Go("Roster"));
            }
            else if(screen=="Replace")
            {
                LineOfText(ref y,x,w,"Start another book?",34,Ink,true);
                LineOfText(ref y,x,w,"Signing a new roster replaces the saved Sōgorō book on this browser.",18,Ink);
                Button(ref y,x,w,"Keep the saved book",()=>Go("Cover"));
                Button(ref y,x,w,"Sign and start this book",StartDesk,true);
            }
            else
            {
                LineOfText(ref y,x,w,"MONSTER AFFAIRS BUREAU   /   SHARED DESK",13,Ink);
                LineOfText(ref y,x,w,"Clerks’ register",36,Ink,true);
                LineOfText(ref y,x,w,"Choose the seats at this desk. A blank signature becomes Clerk 1, Clerk 2, and so on.",17,Ink);
                float bw=(w-18)/4;
                for(int i=0;i<4;i++)
                {
                    int n=i+1; float by=y;
                    Button(ref by,x+i*(bw+6),bw,n.ToString(),()=>{seats=n;},seats==n);
                }
                y+=58;
                for(int i=0;i<seats;i++)
                {
                    int seat=i;
                    LineOfText(ref y,x,w,Marks[i]+"   SEAT "+(i+1),13,SeatInk[i]);
#if UNITY_WEBGL && !UNITY_EDITOR
                    Button(ref y,x,w,String.IsNullOrEmpty(draft[i])?"Write a name":draft[i],()=>EditName(seat));
#else
                    GUI.SetNextControlName("name"+i);
                    GUIStyle field=new GUIStyle(GUI.skin.textField){font=face,fontSize=20,padding=new RectOffset(8,8,7,7)};
                    draft[i]=GUI.TextField(new Rect(x,y,w,42),draft[i],48,field); y+=50;
#endif
                }
                Button(ref y,x,w,"Unfold the board",()=>{if(bookmark!=null)Go("Replace");else StartDesk();},true);
            }
        }
        void DrawBoard(ref float y,float x,float w)
        {
            float fieldH=Mathf.Min(w*(wide ? .58f : 1.1f),480), artY=y+5;
            float dx=w/100, dy=fieldH/100;
            Rect deskArt=new Rect(x,artY,w,fieldH);
            Pic(deskArt,"artisans",false);
            float animation=reduced?100:(Time.unscaledTime-rollStart);
            int piece=screen=="Landed"?Mathf.Clamp(Mathf.FloorToInt((animation-.32f)/.15f)+1,0,desk.position):0;
            Rect cup=new Rect(x+34*dx,artY+43*dy,24*dx,25*dy);
            bool rolling=screen=="Landed" && piece<desk.position;
            if(screen=="Board") Hit(cup,Roll);
            for(int i=0;i<stations.Length;i++)
            {
                int stationIndex=i; Station s=stations[i];
                int[] b=s.bounds;
                Rect cell=new Rect(x+b[0]*dx+1,artY+b[1]*dy+1,b[2]*dx-2,b[3]*dy-2);
                Pic(cell,s.art,false);
                float band=wide?28:32;
                Fill(new Rect(cell.x,cell.yMax-band,cell.width,band),new Color(.055f,.11f,.15f,.89f));
                Label(new Rect(cell.x+3,cell.yMax-band,cell.width-6,band),s.label,wide?15:12,Paper,false,true);
                if(piece==i)
                {
                    float hop=rolling && animation>.32f ? Mathf.Abs(Mathf.Sin((animation-.32f)/.15f*Mathf.PI))*6:0;
                    float ph=Mathf.Min(w*.11f,cell.height*.80f);
                    Pic(new Rect(x+s.foot[0]*dx-ph*.28f,artY+s.foot[1]*dy-ph-hop,ph*.56f,ph),"records-clerk");
                    Fill(new Rect(cell.x,cell.yMax-3,cell.width,3),Gold);
                }
                if(!rolling) Hit(cell,()=>{peekedStation=stationIndex;Go("Station");});
            }
            Fill(cup,new Color(.04f,.09f,.13f,.86f));
            int shown=screen=="Board"?1:(animation<.32f ? 1+(int)(Time.unscaledTime*20)%6 : desk.face);
            float die=Mathf.Min(cup.height*.54f,47);
            DrawDie(new Rect(cup.center.x-die/2,cup.y+3,die,die),shown);
            Label(new Rect(cup.x+2,cup.y+die+5,cup.width-4,cup.height-die-5),screen=="Board"?"Roll the die":"Rolled "+desk.face,wide?16:12,Paper,false,true);
            if(screen=="Board" && focus==0) Fill(new Rect(cup.x,cup.yMax-3,cup.width,3),Gold);
            y=artY+fieldH+14;
            LineOfText(ref y,x,w,Marks[0]+"  "+desk.names[0],18,Ink);
            if(screen=="Landed")
            {
                if (rolling) Button(ref y,x,w,"Settle the piece",()=>rollStart=-5);
                else Button(ref y,x,w,"Open the Sōgorō file at "+stations[desk.position].label,()=>OpenEvidence(false),true);
            }
            Button(ref y,x,w,"Lift the book ribbon",OpenSettings);
        }

        void DrawStation(ref float y,float x,float w)
        {
            Station s=stations[peekedStation];
            LineOfText(ref y,x,w,s.label,32,Ink,true);
            Pic(new Rect(x,y,w,wide?240:180),s.art); y+=wide?254:194;
            LineOfText(ref y,x,w,s.action,19,Ink);
            CollectionEntry art=Array.Find(ArtCatalogue().works,c=>c.id==s.art);
            LineOfText(ref y,x,w,art.role+"   /   "+art.context,16,Ink);
            LineOfText(ref y,x,w,art.credit,14,Ink);
            Button(ref y,x,w,"Return to board",()=>Go(desk.phase),true);
        }

        void DrawDie(Rect r,int value)
        {
            Fill(new Rect(r.x+2,r.y+3,r.width,r.height),Ink); Fill(r,Paper);
            int[,] patterns = {{4,-1,-1,-1,-1,-1},{0,8,-1,-1,-1,-1},{0,4,8,-1,-1,-1},
                {0,2,6,8,-1,-1},{0,2,4,6,8,-1},{0,2,3,5,6,8}};
            for(int n=0;n<6;n++)
            {
                int p=patterns[value-1,n]; if(p<0) break;
                float d=r.width*.115f; float px=r.x+r.width*(.22f+.28f*(p%3)), py=r.y+r.height*(.22f+.28f*(p/3));
                Fill(new Rect(px-d/2,py-d/2,d,d),value==1?Red:Indigo);
            }
        }

        void DrawEvidence(ref float y,float x,float w)
        {
            int i=desk.leaf;
            Leaf leaf=file.pages[i];
            bool review=screen=="Reopen";
            LineOfText(ref y,x,w,(review?"REOPENED FILE":"FILE 04")+"    /    SAKURA SŌGORŌ    /    LEAF "+(i+1)+" OF "+file.pages.Length,13,Ink);
            float left=wide?w*.43f:w, h=wide?364:245, originalY=y;
            Rect plate=new Rect(x,y,left,h);
            Fill(plate,Pale); Pic(plate,leaf.art);
            if(wide){x+=left+22;w-=left+22;} else y+=h+12;
            LineOfText(ref y,x,w,leaf.label,15,Ink);
            LineOfText(ref y,x,w,leaf.title,wide?31:26,Ink,true);
            LineOfText(ref y,x,w,leaf.text,18,Ink);
            LineOfText(ref y,x,w,leaf.source,14,Ink);
            if(wide) y=Mathf.Max(y,originalY+h+8);
            if (i<file.pages.Length-1) Button(ref y,x,w,"Turn to leaf "+(i+2),()=>Turn(1),true);
            else Button(ref y,x,w,review?"Write a margin note":"Choose a classification",()=>Persist(review?"Annotate":"Classify"),true);
            if(i>0) Button(ref y,x,w,"Previous leaf",()=>Turn(-1));
            Button(ref y,x,w,"Inspect this plate and its credit",()=>{plateKey=leaf.art; returnTo=screen; Go("Plate");});
        }

        void DrawPlate(ref float y,float x,float w)
        {
            Leaf leaf=Array.Find(file.pages,p=>p.art==plateKey);
            LineOfText(ref y,x,w,leaf.title,30,Ink,true);
            Texture2D texture=pictures[leaf.art];
            float h=w*texture.height/texture.width;
            Pic(new Rect(x,y,w,h),leaf.art); y+=h+12;
            LineOfText(ref y,x,w,leaf.alt,17,Ink);
            LineOfText(ref y,x,w,leaf.credit+"   ·   "+leaf.licenseLabel,15,Ink);
            Button(ref y,x,w,"Open collection record",()=>Application.OpenURL(leaf.collection));
            Button(ref y,x,w,"Back to evidence",()=>Go(returnTo),true);
        }
    }
}
