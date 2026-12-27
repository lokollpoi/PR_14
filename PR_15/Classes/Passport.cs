using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR_15.Classes
{
    public class Passport
    {
        /// <summary> Имя
        public System.Windows.Media.ImageSource Photo { get; set; }
        public string Name { get; set; }

        /// <summary> Фамилия
        public string FirstName { get; set; }

        /// <summary> Отчество
        public string LastName { get; set; }

        /// <summary> Паспорт выдан
        public string Issued { get; set; }

        /// <summary> Дата выдачи
        public string DateOfIssued { get; set; }

        /// <summary> Код подразделения
        public string DepartmentCode { get; set; }

        /// <summary> Серия и номер
        public string SeriesAndNumber { get; set; }

        /// <summary> Дата рождения
        public string DateOfBirth { get; set; }

        /// <summary> Место рождения
        public string PlaceOfBirth { get; set; }
    }
}
