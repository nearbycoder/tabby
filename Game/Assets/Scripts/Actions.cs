using System;
using UnityEngine;
using static NightShift.Ink;

namespace NightShift
{
    public sealed partial class NightGame
    {
        void HandleMenus()
        {
            string cmd=pad.Click;
            if(page==Page.Controller && pad.Binding>=0)
            {
                if(pad.CaptureButton())
                {
                    score.CueSound(Cue.Rank);Store();
                }
                else if(cmd!=null)pad.Binding=-1;
                return;
            }
            if(pad.LeftPage)cmd="prev";
            if(pad.RightPage)cmd="more";
            if(page==Page.Play && run!=null)
            {
                if(pad.Reroll)cmd="roll";
                if(Input.GetKeyDown(KeyCode.Alpha1))cmd="pick0";
                if(Input.GetKeyDown(KeyCode.Alpha2))cmd="pick1";
                if(Input.GetKeyDown(KeyCode.Alpha3))cmd="pick2";
                if (pageTime<.15f)return;
            }
            if(cmd==null) return;
            if(cmd=="back"){Back();return;}
            if(cmd=="settings" || cmd=="help")
            {
                parent=page;
                score.CueSound(Cue.Tap);
                Go(cmd=="settings"?Page.Settings:Page.Help);return;
            }
            if(cmd!="pick0" && cmd!="pick1" && cmd!="pick2" && cmd!="roll")score.CueSound(Cue.Tap);
            int step=cmd=="prev"?-1:cmd=="more"?1:0;
            switch(page)
            {
                case Page.Title:
#if UNITY_STANDALONE
                    if(cmd=="quit"){Store();Application.Quit();break;}
#endif
                    if(cmd=="start")
                    {
                        if (Active)
                        {
                            Go(Page.Play);run.grace=Math.Max(run.grace,.75f);
                            score.CueSound(Cue.NewWave);
                        }
                        else StartRun();
                    }
                    if(cmd=="new"){confirmAction=1;cancel=page;Go(Page.Confirm);}
                    if(cmd=="wardrobe"){outfit=profile.outfit;Go(Page.Wardrobe);}
                    if(cmd=="toys"){toy=profile.starter;Go(Page.Toys);}
                    if(cmd=="guide"){spirit=profile.district*12;Go(Page.Guide);}
                    if(cmd=="records")Go(Page.Records);
                    break;
                case Page.Pause:
                    if(cmd=="resume")Go(Page.Play);
                    if(cmd=="save"){Store();Go(Page.Title);Note("Shift saved",Mint);}
                    if(cmd=="retire"){cancel=page;confirmAction=0;Go(Page.Confirm);}
                    break;
                case Page.Confirm:
                    if(cmd=="cancel")Go(cancel);
                    if(cmd=="ok")
                    {
                        run.End();
                        if(confirmAction==1)StartRun();
                        else{Go(Page.Results);Store();}
                    }
                    break;
                case Page.Results:
                    if(cmd=="again")StartRun();
                    if(cmd=="home"){run=null;Go(Page.Title);}
                    if(cmd=="wardrobe"){run=null;outfit=profile.outfit;Go(Page.Wardrobe);}
                    break;
                case Page.Wardrobe:
                    if(cmd.StartsWith("skin"))outfit=int.Parse(cmd.Substring(4));
                    if(step!=0){outfit=(outfit+step+12)%12;pad.Focus="skin"+outfit;}
                    if(cmd=="wear")
                    {
                        bool owned=profile.Owns(outfit);
                        if(profile.Wear(outfit))
                        {
                            if(!owned)score.CueSound(Cue.Unlock);
                            Note(Name+(Active?" ready for the next shift":" equipped"),Mint);
                            Store();
                        } else Refuse("Earn more bells during a shift");
                    }
                    break;
                case Page.Toys:
                    if(cmd.StartsWith("toy"))toy=int.Parse(cmd.Substring(3));
                    if(step!=0){toy=(toy+50+10*step)%50;pad.Focus="toy"+toy;}
                    if(cmd=="equip")
                    {
                        profile.starter=toy;
                        Note(catalog.Toys[toy].Name+" set as starter",Mint); Store();
                    }
                    break;
                case Page.Guide:
                    if(cmd.StartsWith("spirit"))spirit=int.Parse(cmd.Substring(6));
                    if(step!=0){spirit=(spirit+120+step*12)%120;pad.Focus="spirit"+spirit;}
                    if(cmd=="route")
                    {
                        profile.district=spirit/12;
                        Note("Start in "+catalog.Spirits[spirit].District,Mint); Store();
                    }
                    break;
                case Page.Settings:
                    if(cmd=="music+" || cmd=="music-")profile.music=Mathf.Clamp(profile.music+(cmd=="music+"?1:-1),0,10);
                    if(cmd=="fx+" || cmd=="fx-")profile.effects=Mathf.Clamp(profile.effects+(cmd=="fx+"?1:-1),0,10);
                    if(cmd=="art")profile.simple=!profile.simple;
                    if(cmd=="shake")profile.still=!profile.still;
                    if(cmd=="numbers")profile.quietNumbers=!profile.quietNumbers;
                    if(cmd=="gamepad")Go(Page.Controller);
                    Store();
                    break;
                case Page.Controller:
                    if(cmd.StartsWith("bind"))pad.Binding=cmd[4]-'0';
                    if(cmd=="resetpad")profile.buttons=pad.Map=Profile.DefaultButtons();
                    Store();
                    break;
                case Page.Play:
                    if(cmd=="roll")
                    {
                        if(!run.Reroll())Refuse("Need more tickets");
                        else {Store();pad.Focus="pick0";}
                    }
                    if(cmd.StartsWith("pick"))
                    {
                        int card=cmd[4]-'0';
                        if(!run.Choose(card))
                        {
                            if(!run.offers[card].sold)Refuse("Need more tickets");
                            return;
                        }
                        if(InPlay)Go(Page.Play);
                        else pad.Focus="next";
                        Store();
                    }
                    if(cmd=="next" && run.Mode==Play.Market)
                    {
                        run.AdvanceWave();Go(Page.Play);Store();
                    }
                    if(cmd=="pause")Go(Page.Pause);
                    break;
            }
        }
        void Refuse(string s){score.CueSound(Cue.Deny);Note(s,Coral);}
    }
}
