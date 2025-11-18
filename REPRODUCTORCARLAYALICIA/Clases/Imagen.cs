using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace REPRODUCTORCARLAYALICIA.Clases
{
    internal class Imagen
    {
        public string rpdImagen;
        public Imagen(string rpdImagen)
        {
            this.rpdImagen = rpdImagen;
        }

        public void Show()
        {
            MessageBox.Show("Mostrando imagen");
        }
    }
}
