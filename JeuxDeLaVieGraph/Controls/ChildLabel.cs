using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JeuxDeLaVieGraph.Controls
{
    public class ChildLabel : Label
    {
        public ChildLabel()
        {
            // Taille imposée
            this.Size = new Size(100, 23);

            // Bordure visible
            this.BorderStyle = BorderStyle.FixedSingle;

            // Texte vide et centré
            this.Text = "";
            this.TextAlign = ContentAlignment.MiddleCenter;
        }
    }
}
