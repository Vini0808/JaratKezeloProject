using System;
using System.Collections.Generic;
using System.Text;

namespace JaratKezeloProject
{
    internal class JaratKezelo
    {
        List<Jarat> jaratList = new List<Jarat>();
        Jarat j;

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

        public void Keses(string jaratszam, int perc)
        {
            foreach (var item in jaratList)
            {
                if(item.JaratSzam == jaratszam)
                {
                    item.Keses += perc;
                    return;
                }
            }
            throw new ArgumentException("Nincs ilyen járat");
        }

        public DateTime MikorIndul (string jaratszam)
        {
            foreach (var item in jaratList)
            {
                if(item.JaratSzam == jaratszam)
                {
                    return item.Indulas.AddMinutes(item.Keses);
                }
            }
            throw new ArgumentException("Nincs ilyen járat");
        }

        public List<string> JaratokRepuloterrol (string repter)
        {
            List <string> jaratok = new List<string>();

            foreach (var item in jaratList)
            {
                if (item.HonnanRepter == repter)
                {
                    jaratok.Add(item.JaratSzam);
                }
            }
            return jaratok;
        }
    }
}
