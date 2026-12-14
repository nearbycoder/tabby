using System;
using System.Collections.Generic;
using UnityEngine;

namespace NightShift
{
    public sealed class Score
    {
        readonly Dictionary<string,AudioClip> library=new Dictionary<string,AudioClip>();
        readonly Dictionary<string,float> next=new Dictionary<string,float>();
        readonly AudioSource[] voices=new AudioSource[14];
        readonly AudioSource[] tracks=new AudioSource[2];
        readonly Profile profile;
        int slot,channel,notes;
        float previousNote;
        string current;
        public Score(GameObject root,Profile profile)
        {
            this.profile=profile;
            foreach(var clip in Resources.LoadAll<AudioClip>("Audio"))
            {
                library[clip.name]=clip;
                // Resources.Load can return the clip metadata before its
                // samples are ready. Request the data before waiting on it.
                if(clip.loadState==AudioDataLoadState.Unloaded)clip.LoadAudioData();
            }
            for(int i=0;i<voices.Length;i++)voices[i]=Source(root,false);
            for(int i=0;i<tracks.Length;i++)tracks[i]=Source(root,true);
        }
        AudioSource Source(GameObject root,bool loop)
        {
            var src=root.AddComponent<AudioSource>();
            src.playOnAwake=false;src.loop=loop;src.spatialBlend=0;src.volume=0;
            return src;
        }
        public void Track(string id,float weight=1)
        {
            if (id!=current && library.TryGetValue("theme"+id,out var clip) && clip.loadState==AudioDataLoadState.Loaded)
            {
                current=id;channel=1-channel;
                var t=tracks[channel];t.Stop(); t.volume=0;
                t.clip=clip;t.Play();
            }
            for(int i=0;i<tracks.Length;i++)
            {
                var t=tracks[i];
                float target=i==channel?.075f*profile.music*weight:0;
                t.volume=Mathf.MoveTowards(t.volume,target,Time.unscaledDeltaTime*.85f);
                if(i!=channel && t.volume<=0 && t.isPlaying)t.Stop();
            }
        }
        void Play(string id,float volume,float min=.04f,float pitch=1)
        {
            float now=Time.unscaledTime;
            if(profile.effects==0 || next.TryGetValue(id,out var due) && due>now)return;
            if (!library.TryGetValue(id,out var clip) || clip.loadState!=AudioDataLoadState.Loaded)return;
            next[id]=now+min;
            var source=voices[slot];
            slot=(slot+1)%voices.Length;
            source.clip=clip;source.pitch=pitch;
            source.volume=volume*profile.effects*.1f;
            source.Play();
        }
        public void CueSound(Cue cue)
        {
            switch(cue)
            {
                case Cue.Shot: Play("toss",.26f,.102f);break;
                case Cue.Pop: Play("pop",.39f,.06f);break;
                case Cue.Crit: Play("pop",.58f,.056f,1.36f);break;
                case Cue.Spark: Play("pop",.35f,.055f,.78f);break;
                case Cue.Pickup:
                    if (Time.unscaledTime-previousNote>.85f)notes=0;
                    previousNote=Time.unscaledTime;
                    int n=notes++%5;
                    Play("gem",.46f,.058f,n==0?.75f:n==1?.84f:n==2?1:n==3?1.125f:1.26f);
                    break;
                case Cue.Bell: Play("bell",.65f);break;
                case Cue.Dash: Play("dash",.7f);break;
                case Cue.Heart: Play("heal",.58f,.32f);break;
                case Cue.Hurt: Play("ouch",.7f);Play("mew",.55f,.1f,.86f);break;
                case Cue.Burst: Play("burst",.45f,.16f);break;
                case Cue.Swipe: Play("dash",.40f,.18f,1.45f);break;
                case Cue.Electric: Play("zap",.49f,.15f);break;
                case Cue.Purr: Play("fever",.74f);Play("mew",.7f);break;
                case Cue.Evolve: case Cue.Unlock: Play("evolve",.78f);break;
                case Cue.Grow: Play("level",.85f);break;
                case Cue.Boss: Play("alert",.67f);break;
                case Cue.Danger: Play("zap",.4f,.3f,.65f);break;
                case Cue.Clear: Play("clear",.77f);break;
                case Cue.NewWave: Play("enter",.57f);break;
                case Cue.Finish: Play("lose",.62f);break;
                case Cue.Deny: Play("no",.55f);break;
                case Cue.Reroll: Play("roll",.55f);break;
                case Cue.Rank: Play("tap",.79f,.08f,1.24f);break;
                default: Play("tap",.71f);break;
            }
        }
    }
}
