using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dz252525
{
    public class Contribution
    {
        public string fullName { get; set; }
        public decimal contributionSumm { get; set; }
        public static double percent { get ;} = 0.10;

        public Contribution(string fullName, decimal contributionSumm)
        {
            this.fullName = fullName;
            this.contributionSumm = contributionSumm;

        }
        public static Contribution operator ++(Contribution contribution)
        {
            contribution.contributionSumm += (contribution.contributionSumm * (decimal)percent);
            return contribution;
        }
        public static double Getpercent() 
        {
            return percent;
        }
    }
}
