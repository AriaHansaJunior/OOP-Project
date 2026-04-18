using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace CoMelFoodWars
{
    public class Sound
    {
        WindowsMediaPlayer soundBGM = new WindowsMediaPlayer();
        WindowsMediaPlayer soundSFX = new WindowsMediaPlayer();

        public int BGMVolume()
        {
            return soundBGM.settings.volume;
        }
        public int SFXVolume()
        {
            return soundSFX.settings.volume;
        }

        public void AdjustBGM(int bgmVolume)
        {
            soundBGM.settings.volume = bgmVolume;
        }
        public void AdjustSFX(int sfxVolume)
        {
            soundSFX.settings.volume = sfxVolume;
        }

        public void PlaySound(string status)
        {
            if (status == "play")
            {
                soundBGM.URL = Application.StartupPath + "\\sound\\sound_play.mp3";
                soundBGM.controls.play();
            }
            else if (status == "wrong")
            {
                soundSFX.URL = Application.StartupPath + "\\sound\\sound_fail.mp3";
                soundSFX.controls.play();
            }
            else if (status == "correct")
            {
                soundSFX.URL = Application.StartupPath + "\\sound\\sound_correct.mp3";
                soundSFX.controls.play();
            }
            else if (status == "win")
            {
                soundBGM.URL = Application.StartupPath + "\\sound\\sound_win.mp3";
                soundBGM.controls.play();
            }
            else if (status == "lose")
            {
                soundBGM.URL = Application.StartupPath + "\\sound\\sound_lose.mp3";
                soundBGM.controls.play();
            }
        }

        public void StopBGM()
        {
            soundBGM.controls.stop();
        }

        public void StopSFX()
        {
            soundSFX.controls.stop();
        }
    }
}
