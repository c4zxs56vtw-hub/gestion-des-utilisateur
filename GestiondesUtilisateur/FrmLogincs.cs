using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GestiondesUtilisateur
{
    public partial class FrmLogincs : Form
    {
        public FrmLogincs()
        {
            InitializeComponent();
        }

        private void FrmLogincs_Load(object sender, EventArgs e)
        {
			s
			string mdp = txtMdp.Text;
			if (string.IsNullOrEmpty(identifiant) || string.IsNullOrEmpty(mdp))
			{
				MessageBox.Show("Veuillez remplir tous les champs.");
				return;
			}
		}
    }
}
