using System.Drawing;
using System.Windows.Forms;

namespace JeuxDeLaVieGraph.Controls
{
    public class ChildPictureBox : PictureBox
    {
        public ChildPictureBox(int n)
        {
            // Taille : carré de côté 5 * n
            int size = 5 * n;
            this.Size = new Size(5 * n, size);

            // Couleur de fond foncée
            this.BackColor = Color.DarkSlateGray;

            // Optionnel : rendre visible la bordure si tu veux
            this.BorderStyle = BorderStyle.None;
        }
    }
}

