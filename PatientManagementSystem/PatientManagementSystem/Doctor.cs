using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PatientManagementSystem
{
    internal class Doctor : Person
    {
        public string Specialization { get; set; }

        public Doctor(long id, 
            string firstName, 
            string lastName, 
            DateOnly dateOfBirth, 
            string gender, 
            long mobileNumber, 
            string email, 
            string address, 
            string specialization) 
            :base(id, firstName, lastName, dateOfBirth, gender, mobileNumber, email, address )
        {
            Specialization = specialization;
        }

        public override string ToString()
        {
            return base.ToString() + $"Specialization: {Specialization}";
        }

    }
}
