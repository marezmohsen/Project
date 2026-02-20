using Project.Data;
using Project.Models;

namespace Project.Services
{
    public static class DatabaseSeeder
    {
        public static void SeedVaccines(ApplicationDbContext context)
        {
            // Check if vaccines already exist
            if (context.Vaccines.Any())
            {
                return; // Database has been seeded
            }

            var vaccines = new List<Vaccine>
            {
                new Vaccine
                {
                    VaccineName = "BCG",
                    Description = "Bacillus Calmette-Guérin vaccine protects against tuberculosis",
                    DosesCount = 1,
                    AgeInDays = 0,
                    MaxDelayDays = 30,
                    SideEffects = "Mild fever, small scar at injection site, local swelling"
                },
                new Vaccine
                {
                    VaccineName = "Hepatitis B",
                    Description = "Protects against Hepatitis B virus infection",
                    DosesCount = 4,
                    AgeInDays = 0,
                    MaxDelayDays = 30,
                    SideEffects = "Soreness at injection site, mild fever, fatigue"
                },
                new Vaccine
                {
                    VaccineName = "Polio (OPV)",
                    Description = "Oral Polio Vaccine protects against poliomyelitis",
                    DosesCount = 5,
                    AgeInDays = 60,
                    MaxDelayDays = 14,
                    SideEffects = "Rare: mild diarrhea, allergic reactions"
                },
                new Vaccine
                {
                    VaccineName = "DTP (Pentavalent)",
                    Description = "Combined vaccine for Diphtheria, Tetanus, Pertussis, Hepatitis B, and Hib",
                    DosesCount = 4,
                    AgeInDays = 60,
                    MaxDelayDays = 14,
                    SideEffects = "Fever, irritability, soreness, redness at injection site"
                },
                new Vaccine
                {
                    VaccineName = "MMR",
                    Description = "Measles, Mumps, and Rubella vaccine",
                    DosesCount = 2,
                    AgeInDays = 365,
                    MaxDelayDays = 30,
                    SideEffects = "Mild fever, rash, temporary joint pain"
                },
                new Vaccine
                {
                    VaccineName = "Chickenpox (Varicella)",
                    Description = "Protects against chickenpox virus",
                    DosesCount = 1,
                    AgeInDays = 365,
                    MaxDelayDays = 30,
                    SideEffects = "Mild fever, soreness, small rash"
                },
                new Vaccine
                {
                    VaccineName = "Hepatitis A",
                    Description = "Protects against Hepatitis A virus",
                    DosesCount = 2,
                    AgeInDays = 365,
                    MaxDelayDays = 30,
                    SideEffects = "Soreness, headache, mild fever"
                },
                new Vaccine
                {
                    VaccineName = "Pneumococcal (PCV)",
                    Description = "Protects against pneumococcal infections",
                    DosesCount = 4,
                    AgeInDays = 60,
                    MaxDelayDays = 14,
                    SideEffects = "Fever, drowsiness, loss of appetite"
                },
                new Vaccine
                {
                    VaccineName = "Rotavirus",
                    Description = "Oral vaccine protecting against rotavirus gastroenteritis",
                    DosesCount = 3,
                    AgeInDays = 60,
                    MaxDelayDays = 14,
                    SideEffects = "Mild diarrhea, vomiting, irritability"
                },
                new Vaccine
                {
                    VaccineName = "Influenza",
                    Description = "Annual flu vaccine",
                    DosesCount = 1,
                    AgeInDays = 180,
                    MaxDelayDays = 365,
                    SideEffects = "Soreness, low-grade fever, fatigue"
                }
            };

            context.Vaccines.AddRange(vaccines);
            context.SaveChanges();
        }

        public static void Initialize(ApplicationDbContext context)
        {
			context.Database.EnsureCreated();
			SeedVaccines(context);
        }
    }
}
