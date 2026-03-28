using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdoptionTracker.Classes
{
    public class Pet
    {
        // 5 properties
        public string Name { get; set; }
        public string Type { get; set; }
        public string Breed { get; set; }
        public int Age { get; set; }
        public decimal AdoptionFee { get; set; }

        // Constructor
        public Pet(string name, string type, string breed, int age, decimal adoptionFee)
        {
            Name = name;
            Type = type;
            Breed = breed;
            Age = age;
            AdoptionFee = adoptionFee;
        }

        // Method 1
        public string GetPetSummary()
        {
            return $"{Name} | {Type} | {Breed} | {Age} years old | Fee: ${AdoptionFee}";
        }

        // Method 2
        public string GetAdoptionMessage()
        {
            return $"{Name} is ready for adoption!";
        }
    }
}