using FactorioRCon.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorioRCon.Models
{
    public class MainModel : NotifyProperty
    {
        private string response = "";
        public string Response
        {
            get { return this.response; }
            set { this.response = value; NotifyPropertyChanged(); }
        }
    }
}
