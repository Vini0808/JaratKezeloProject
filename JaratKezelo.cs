using System;
using System.Collections.Generic;
using System.Text;

namespace JaratKezeloProject
{
    internal class JaratKezelo
    {
        List<Jarat> jaratList = new List<Jarat>();

        public List<Jarat> JaratList { get => jaratList; set => jaratList = value; }

        public void UjJarat(string jaratSzam, string repterHonnan, string repterHova, DateTime indulas)
        {
            if(indulas < DateTime.Now)
            {
                throw new ArgumentException("Indulási dátum nme lehjet múltban");
            }
            foreach (var item in jaratList)
            {
                if(item.JaratSzam == jaratSzam)
                {
                    throw new InvalidOperationException("Ilyen járat már létezik");
                }
            }

            Jarat j  = new Jarat(jaratSzam,  repterHonnan, repterHova, indulas, 0);    
            jaratList.Add(j);
        }

        public void Keses(string jaratszam)
        {

        }

        public DateTime MikorIndul (string jaratszam)
        {
            return DateTime.Now;
        }

        public List<string> JaratokRepuloterrol (string repter)
        {
            List <string> jaratok = new List<string>();
            return jaratok;
        }
    }
}
