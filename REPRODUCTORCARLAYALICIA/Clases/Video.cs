using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace REPRODUCTORCARLAYALICIA.Clases
{
    internal class Video: Reproductor
    {
        public string rpdVideo;
        public Video(string rpdVideo)
        {
           this.rpdVideo = rpdVideo;
        }
        public void Play()
        {
          MessageBox.Show("Reproduciendo video");
        }
    }
}
