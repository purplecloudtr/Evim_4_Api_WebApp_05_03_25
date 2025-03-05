using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedProjectClassLib.ViewModels
{
    public class EditViewModel
    {
        //public int Id { get; set; }       // Intelisense önerdi

        public string Password { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
