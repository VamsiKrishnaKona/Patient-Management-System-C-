using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PatientManagementSystem
{
    internal class Person
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateOnly DateOfBirth { get; set; }   
        public string Gender { get; set; }
        public long MobileNumber { get; set; }
        public string Email {  get; set; }
        public string Address { get; set; }

        public Person(long id, string firstName, string lastName, DateOnly dateOfBirth, string gender, long mobileNumber, string email, string address)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            MobileNumber = mobileNumber;
            Email = email;
            Address = address;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {FirstName} {LastName}, " +
                   $"Date of Birth: {DateOfBirth}, Gender: {Gender}, " +
                   $"Mobile: {MobileNumber}, Email: {Email}, Address: {Address}";
        }
    }
}
