using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace REPRODUCTORCARLAYALICIA.Clases
{
    internal class Musica: Reproductor
    {
        public string rpdMusica;

        public Musica(string rpdMusica)
        {
            this.rpdMusica = rpdMusica;
        }
     
        public void Play()
        {
            MessageBox.Show("Reproduciendo musica");
        }

    }
}
