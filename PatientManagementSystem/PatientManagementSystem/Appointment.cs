using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientManagementSystem
{
    internal class Appointment
    {
        //appt_id (PK), patient_id (FK), doctor_id (FK), start_ts, end_ts, status
        public long AppointmentId { get; set; }
        public Doctor Doctor { get; set; }
        public Patient patient { get; set; }
        public DateTime StartTS { get; set; }
        public DateTime EndTS { get; set; }

    }
}
