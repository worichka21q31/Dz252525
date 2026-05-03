using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dz252525
{
    public class Applicant
    {
        public string fullName { get; set; }
        public double avaregeBalAttestat { get; set; }
        public double avaregebalAchivmed { get; set; }
        public int[] data { get; set; } = new int[3];
        public Applicant(string fullName, double avaregeBalAttestat, double avaregebalAchivmed, int[] data) 
        {
            this.fullName = fullName;
            this.avaregebalAchivmed = avaregebalAchivmed;
            this.avaregeBalAttestat = avaregeBalAttestat;
            this.data = data;
        }
        public static bool operator >(Applicant left, Applicant right)
        {
            if (left.avaregeBalAttestat == right.avaregeBalAttestat)
            {
                return left.avaregeBalAttestat > right.avaregeBalAttestat;
            }
            else
            {
                return left.avaregebalAchivmed > right.avaregebalAchivmed;
            }
        }
        public static bool operator < (Applicant left, Applicant right) 
        {
            return !(left > right);
        }
    }
}
