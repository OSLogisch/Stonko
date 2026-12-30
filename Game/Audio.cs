using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Input;
using Stonko;

sealed partial class City
{
    readonly Dictionary<string,SoundEffect> samples=new();
    readonly Dictionary<string,SoundEffectInstance> loops=new();
    static string AudioPath=>Path.Combine(Path.GetDirectoryName(SavePath)!,"audio.cfg");
    int music=5,sfx=7;
    bool muted;
    long lastHover,lastCoin;
    string? current;
    float gainMusic;

    void LoadAudio()
    {
        try
        {
            if(File.Exists(AudioPath) && File.ReadAllBytes(AudioPath) is [<=10,<=10,<=1] cfg)
                (music,sfx,muted)=(cfg[0],cfg[1],cfg[2]!=0);
            string root=Path.Combine(AppContext.BaseDirectory,"audio");
            foreach(string path in Directory.GetFiles(Path.Combine(root,"sfx"),"*.wav"))
            {
                using var file=File.OpenRead(path);
                samples.Add(Path.GetFileNameWithoutExtension(path),SoundEffect.FromStream(file));
            }
            foreach(string path in Directory.GetFiles(root,"*.ogg"))
            {
                using var ogg=new NVorbis.VorbisReader(path);
                var data=new byte[checked((int)ogg.TotalSamples*ogg.Channels*2)];
                var buffer=new float[8192];
                int pos=0,n;
                while((n=ogg.ReadSamples(buffer,0,buffer.Length))>0)
                    for(int i=0;i<n;i++)
                    {
                        short sample=(short)(Math.Clamp(buffer[i],-1,1)*32767);
                        data[pos++]=(byte)sample;
                        data[pos++]=(byte)(sample>>8);
                    }
                string key=Path.GetFileName(path).Split('-')[0];
                samples[key]=new SoundEffect(data,0,pos,ogg.SampleRate,(AudioChannels)ogg.Channels,0,pos/(2*ogg.Channels));
                var loop=samples[key].CreateInstance();
                loop.IsLooped=true;
                loops.Add(key,loop);
            }
        }
        catch(Exception e) when(e is NoAudioHardwareException or DllNotFoundException || StorageError(e))
        {
            Console.Error.WriteLine(e.Message);
            DisposeAudio();
        }
    }

    void DisposeAudio()
    {
        foreach(var loop in loops.Values) loop.Dispose();
        foreach(var sample in samples.Values) sample.Dispose();
        loops.Clear();
        samples.Clear();
    }

    void Mix()
    {
        if(loops.Count==0) return;
        string target=choosingCity || choosingBoard || setupPage!=0 || screen==Screen.Home ? "menu" :
            run.State==Phase.Shop ? "shop" : "run";
        float volume=muted || target!=current ? 0 : music*.06f;
        if(current!=null && gainMusic!=volume)
        {
            gainMusic=Math.Clamp(volume,gainMusic-.055f,gainMusic+.055f);
            loops[current].Volume=gainMusic;
        }
        if(current==target || gainMusic>0) return;
        if(current!=null) loops[current].Stop();
        current=target;
        loops[target].Volume=0;
        loops[target].Play();
    }

    void Cue(string key)
    {
        if(muted || sfx==0 || !samples.TryGetValue(key,out var sample)) return;
        long now=Environment.TickCount64;
        if(key=="ui-hover") { if(now-lastHover<105) return; lastHover=now; }
        if(key is "money" or "rent-income") { if(now-lastCoin<140) return; lastCoin=now; }
        sample.Play(sfx*.08f,0,0);
    }

    void Volume(Keys key)
    {
        if(key==Keys.M) muted=!muted;
        if(key==Keys.S) sfx=(sfx+1)%11;
        if(key==Keys.L) music=(music+1)%11;
        try { WriteFile(AudioPath,file=>file.Write(new byte[]{(byte)music,(byte)sfx,(byte)(muted?1:0)})); }
        catch(Exception e) when(StorageError(e)) { notice="Audio nicht gespeichert"; }
    }
}
