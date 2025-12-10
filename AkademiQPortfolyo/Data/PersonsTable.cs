using System;
using System.Collections.Generic;

namespace AkademiQPortfolyo.Data
{
    public partial class PersonsTable
    {
        public PersonsTable()
        {
            ArticlesTables = new HashSet<ArticlesTable>();
            AwardsTables = new HashSet<AwardsTable>();
            CertificateTables = new HashSet<CertificateTable>();
            EducationTables = new HashSet<EducationTable>();
            ExperienceTables = new HashSet<ExperienceTable>();
            PhoneNumbersTables = new HashSet<PhoneNumbersTable>();
            ProjectTables = new HashSet<ProjectTable>();
            ServicesTables = new HashSet<ServicesTable>();
            SkillsTables = new HashSet<SkillsTable>();
            SocialLinksTables = new HashSet<SocialLinksTable>();
            TestimonialsTables = new HashSet<TestimonialsTable>();
        }

        public int PersonId { get; set; }
        public string? NameSurname { get; set; }
        public string? Title { get; set; }
        public string? PhotoUrl { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public string? WebUrl { get; set; }
        public string? CvUrl { get; set; }

        public virtual ICollection<ArticlesTable> ArticlesTables { get; set; }
        public virtual ICollection<AwardsTable> AwardsTables { get; set; }
        public virtual ICollection<CertificateTable> CertificateTables { get; set; }
        public virtual ICollection<EducationTable> EducationTables { get; set; }
        public virtual ICollection<ExperienceTable> ExperienceTables { get; set; }
        public virtual ICollection<PhoneNumbersTable> PhoneNumbersTables { get; set; }
        public virtual ICollection<ProjectTable> ProjectTables { get; set; }
        public virtual ICollection<ServicesTable> ServicesTables { get; set; }
        public virtual ICollection<SkillsTable> SkillsTables { get; set; }
        public virtual ICollection<SocialLinksTable> SocialLinksTables { get; set; }
        public virtual ICollection<TestimonialsTable> TestimonialsTables { get; set; }
    }
}
