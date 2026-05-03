using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dz252525
{
    public class Entrance
    {
        public double passingBall { get; set; } = 4.5;
        public bool Check(Applicant obj)
        {
            return passingBall >= obj.avaregeBalAttestat;
        }
    }
}
