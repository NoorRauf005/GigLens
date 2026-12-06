using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiglensApp.Models
{
    public class SalaryInfo : BaseEntity
    {
        private string _jobTitle;
        private decimal _averageSalary;
        private decimal _minSalary;
        private decimal _maxSalary;

        public string JobTitle
        {
            get { return _jobTitle; }
            set { _jobTitle = value; }
        }

        public decimal AverageSalary
        {
            get { return _averageSalary; }
            set { _averageSalary = value; }
        }

        public decimal MinSalary
        {
            get { return _minSalary; }
            set { _minSalary = value; }
        }

        public decimal MaxSalary
        {
            get { return _maxSalary; }
            set { _maxSalary = value; }
        }

        public override string ToString()
        {
            return _jobTitle + " | Avg: $" + _averageSalary;
        }
    }
}