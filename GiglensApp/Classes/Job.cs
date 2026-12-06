using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiglensApp.Models
{
    public class Job : BaseEntity
    {
        private string _jobTitle;
        private decimal _salary;
        private string _experienceLevel;
        private string _employmentType;
        private string _location;
        private string _skills;
        private int _yearsExperience;
        private DateTime _postingDate;
        private string _companyName;
        private string _jobId;
        private string _companySize;
        private string _employeeResidence;
        private int _remoteRatio;
        private string _educationRequired;
        private string _industry;
        private DateTime _applicationDeadline;

        public string JobTitle
        {
            get { return _jobTitle; }
            set { _jobTitle = value; }
        }

        public decimal Salary
        {
            get { return _salary; }
            set { _salary = value; }
        }

        public string ExperienceLevel
        {
            get { return _experienceLevel; }
            set { _experienceLevel = value; }
        }

        public string EmploymentType
        {
            get { return _employmentType; }
            set { _employmentType = value; }
        }

        public string Location
        {
            get { return _location; }
            set { _location = value; }
        }

        public string Skills
        {
            get { return _skills; }
            set { _skills = value; }
        }

        public int YearsExperience
        {
            get { return _yearsExperience; }
            set { _yearsExperience = value; }
        }

        public DateTime PostingDate
        {
            get { return _postingDate; }
            set { _postingDate = value; }
        }

        public string CompanyName
        {
            get { return _companyName; }
            set { _companyName = value; }
        }

        public string JobId
        {
            get { return _jobId; }
            set { _jobId = value; }
        }

        public string CompanySize
        {
            get { return _companySize; }
            set { _companySize = value; }
        }

        public string EmployeeResidence
        {
            get { return _employeeResidence; }
            set { _employeeResidence = value; }
        }

        public int RemoteRatio
        {
            get { return _remoteRatio; }
            set { _remoteRatio = value; }
        }

        public string EducationRequired
        {
            get { return _educationRequired; }
            set { _educationRequired = value; }
        }

        public string Industry
        {
            get { return _industry; }
            set { _industry = value; }
        }

        public DateTime ApplicationDeadline
        {
            get { return _applicationDeadline; }
            set { _applicationDeadline = value; }
        }

        public List<string> GetSkillsList()
        {
            if (string.IsNullOrEmpty(_skills))
                return new List<string>();

            List<string> skillList = new List<string>();
            string[] parts = _skills.Split(',');
            foreach (string s in parts)
            {
                skillList.Add(s.Trim());
            }
            return skillList;
        }

        public bool IsRemoteFriendly()
        {
            return _remoteRatio >= 50 ||
                   (!string.IsNullOrWhiteSpace(_location) &&
                    _location.IndexOf("Remote", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        public string GetSalaryBand()
        {
            if (_salary >= 150000) return "Premium";
            if (_salary >= 100000) return "High";
            if (_salary >= 70000) return "Mid";
            return "Entry";
        }

        public bool IsApplicationOpen(DateTime currentDate)
        {
            return _applicationDeadline == DateTime.MinValue ||
                   _applicationDeadline.Date >= currentDate.Date;
        }

        public override string ToString()
        {
            return _jobTitle + " | " + _companyName + " | " + _location +
                   " | $" + _salary.ToString("N0") + " | " + GetSalaryBand();
        }
    }
}
