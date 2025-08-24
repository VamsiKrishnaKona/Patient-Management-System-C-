using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientManagementSystem
{
    internal class Patient : Person
    {
        private string MedicalHistory {  get; set; }

        public Patient(long id,
            string firstName,
            string lastName,
            DateOnly dateOfBirth,
            string gender,
            long mobileNumber,
            string email,
            string address,
            string medicalHistory
            ) : base(id, firstName, lastName, dateOfBirth, gender, mobileNumber, email, address ) 
        {
            MedicalHistory = medicalHistory;
        }

        public override string ToString()
        {
            return base.ToString() + $"Medical History: {MedicalHistory}";
        }
    }
}
