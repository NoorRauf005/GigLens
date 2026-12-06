using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiglensApp.Models
{
    public class Skill : BaseEntity
    {
        private string _skillName;
        private int _frequency;

        public string SkillName
        {
            get { return _skillName; }
            set { _skillName = value; }
        }

        public int Frequency
        {
            get { return _frequency; }
            set { _frequency = value; }
        }

        public override string ToString()
        {
            return _skillName + " - " + _frequency + " postings";
        }
    }
}