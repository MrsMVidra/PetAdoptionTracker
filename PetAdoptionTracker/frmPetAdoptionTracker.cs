using PetAdoptionTracker.Classes;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PetAdoptionTracker
{
    public partial class frmPetAdoptionTracker : Form
    {
        private List<Pet> pets = new List<Pet>();
        public frmPetAdoptionTracker()

        {
            InitializeComponent();

            btnAddPet.Click += btnAddPet_Click;
            btnLoadSamplePets.Click += btnLoadSamplePets_Click;
            btnClear.Click += btnClear_Click;
        }
        private void btnAddPet_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtAge.Text.Trim(), out int age))
            {
                MessageBox.Show("Please enter a valid age.");
                txtAge.Focus();
                return;
            }

            if (!decimal.TryParse(txtAdoptionFee.Text.Trim(), out decimal fee))
            {
                MessageBox.Show("Please enter a valid adoption fee.");
                txtAdoptionFee.Focus();
                return;
            }

            Pet newPet = new Pet(
                txtName.Text,
                txtType.Text,
                txtBreed.Text,
                age,
                fee
            );

            pets.Add(newPet);
            lstPets.Items.Add(newPet.GetPetSummary());
            lblStatus.Text = newPet.GetAdoptionMessage();

            ClearInputs();
        }

        private void btnLoadSamplePets_Click(object sender, EventArgs e)
        {
            lstPets.Items.Clear();
            pets.Clear();

            pets.Add(new Pet("Bella", "Dog", "Labrador", 3, 150));
            pets.Add(new Pet("Milo", "Cat", "Tabby", 2, 100));
            pets.Add(new Pet("Coco", "Dog", "Poodle", 4, 175));
            pets.Add(new Pet("Luna", "Cat", "Siamese", 1, 125));
            pets.Add(new Pet("Max", "Dog", "Beagle", 5, 130));

            foreach (Pet pet in pets)
            {
                lstPets.Items.Add(pet.GetPetSummary());
            }

            lblStatus.Text = "5 sample pet objects loaded.";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
            lblStatus.Text = "Inputs cleared.";
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtType.Clear();
            txtBreed.Clear();
            txtAge.Clear();
            txtAdoptionFee.Clear();
            txtName.Focus();
        }

    }
}
