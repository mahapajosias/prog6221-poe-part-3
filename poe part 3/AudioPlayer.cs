using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


public class AudioPlayer
{
    public static void PlayGreeting()
    {
        try
        {
            SoundPlayer player = new SoundPlayer("Cybersecurity bot.wav");
            player.Play();
        }
        catch
        {
            MessageBox.Show("Audio could not be played.");
        }
    }
}

