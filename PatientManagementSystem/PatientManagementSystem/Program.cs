namespace PatientManagementSystem
{
    internal class Display
    {
        static List<Doctor> doctors = new List<Doctor>();
        static List<Patient> patients = new List<Patient>();
        static List<Appointment> appointments = new List<Appointment>();
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n--- Patient Management System ---");
                Console.WriteLine("1. Add Patient");
                Console.WriteLine("2. Add Doctor");
                Console.WriteLine("3. View Patients");
                Console.WriteLine("4. View Doctors");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");

                String choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddPatient(); break;
                    case "2": AddDoctor(); break;
                    case "3": ViewPatients(); break;
                    case "4": ViewDoctors(); break;
                    case "5": break;
                    default:
                        Console.WriteLine("Invalid choice. Try Again.");
                        break;
                }
            }
        }

        static void AddPatient()
        {
            Console.Write("Enter Patient ID: ");
            long id = long.Parse(Console.ReadLine());

            Console.Write("Enter FirstName: ");
            string firstName = Console.ReadLine();

            Console.Write("Enter LastName: ");
            string lastName = Console.ReadLine();

            Console.WriteLine("Enter Date Of Birth (yyyy-MM-dd): ");
            DateOnly dateOfBirth = DateOnly.Parse(Console.ReadLine());

            Console.Write("Enter Gender: ");
            string gender = Console.ReadLine();

            Console.WriteLine("Enter Mobile Number: ");
            long mobileNumber = long.Parse(Console.ReadLine());

            Console.WriteLine("Enter Email ID: ");
            string email = Console.ReadLine();

            Console.WriteLine("Enter Address: ");
            string address = Console.ReadLine();

            Console.Write("Enter Medical History: ");
            string medicalHistory = Console.ReadLine();

            patients.Add(new Patient(id, firstName, lastName, dateOfBirth, gender, mobileNumber, email, address ,medicalHistory));
            Console.WriteLine("Patient added successfully!");
        }

        static void AddDoctor()
        {
            Console.Write("Enter Doctor ID: ");
            long id = long.Parse(Console.ReadLine());

            Console.Write("Enter Doctor FirstName: ");
            string firstName = Console.ReadLine();

            Console.Write("Enter Doctor LastName: ");
            string lastName = Console.ReadLine();

            Console.WriteLine("Enter Doctor Date Of Birth (yyyy-MM-dd): ");
            DateOnly dateOfBirth = DateOnly.Parse(Console.ReadLine());

            Console.Write("Enter Doctor Gender: ");
            string gender = Console.ReadLine();

            Console.WriteLine("Enter Doctor Mobile Number: ");
            long mobileNumber = long.Parse(Console.ReadLine());

            Console.WriteLine("Enter Doctor Email ID: ");
            string email = Console.ReadLine();

            Console.WriteLine("Enter Doctor Address: ");
            string address = Console.ReadLine();

            Console.WriteLine("Enter Doctor Specialization: ");
            string specialization = Console.ReadLine();

            doctors.Add(new Doctor(id, firstName, lastName, dateOfBirth, gender, mobileNumber, email, address, specialization));
        }

        static void ViewPatients()
        {
            Console.WriteLine("\n--- Patients List ---");
            foreach (Patient patient in patients) {

                Console.WriteLine(patient);
            }
        }


        static void ViewDoctors()
        {
            Console.WriteLine("\n--- Doctors List ---");
            foreach (Doctor doctor in doctors)
            {
                Console.WriteLine(doctor);
            }
        }
    }
}
